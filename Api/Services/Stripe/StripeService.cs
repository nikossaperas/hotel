using System;
using Api.Interfaces;
using Framework.Helpers;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Models;
using Stripe;
using System.Globalization;
using Api.Helpers;
using Api.Configuration;
using Microsoft.Extensions.Options;
using Framework.Models.Stripe;

namespace Api.Services.Stripe
{
	public class StripeService : IStripeService
	{
		private IFirebaseAuthService FirebaseAuthService { get; set; }
		private IHttpRequestService HttpRequestService { get; set; }
		private IFirebaseRestClientService FirebaseRestClientService { get; set; }
		private ILogger<StripeService> Logger { get; set; }
		private IReservationService ReservationService { get; set; }
		private ApiConfiguration ApiConfiguration { get; set; }
		private IPollyService PollyService { get; set; }
		private IInMemoryCache<PaymentRequest> StripeCache { get; set; }
		private IMailerService Mailer { get; set; }

		public StripeService(IMailerService mailer, IInMemoryCache<PaymentRequest> stripeCache, IPollyService pollyService, IOptionsSnapshot<ApiConfiguration> apiConfiguration, IReservationService reservationService, IFirebaseAuthService firebaseAuthService, IFirebaseRestClientService firebaseRestClientService, IHttpRequestService httpRequestService, ILogger<StripeService> logger)
		{
			this.FirebaseAuthService = firebaseAuthService;
			this.HttpRequestService = httpRequestService;
			this.FirebaseRestClientService = firebaseRestClientService;
			this.ReservationService = reservationService;
			this.ApiConfiguration = apiConfiguration.Value;
			this.PollyService = pollyService;
			this.StripeCache = stripeCache;
			this.Mailer = mailer;
			this.Logger = logger;
		}

		public async Task<bool> SubmitPayment(string requestKey, string requestType, string installationId, string paymentId, string userFirebaseToken)
		{
			try
			{
				bool firebaseAuthorized = await this.FirebaseAuthService.VerifyFirebaseAuthToken(userFirebaseToken);

				if (!firebaseAuthorized)
					throw new UnauthorizedAccessException();

				string collectionItemUrlPath;

				string total;
				string reservationCode;
				switch (requestType)
				{
					case nameof(MealRequest):
						{
							collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<MealRequest>(requestKey);
							MealRequest mealRequest = await this.FirebaseRestClientService.GetCollectionItem<MealRequest>(collectionItemUrlPath);

							if (mealRequest == null)
								return false;

							total = mealRequest.Total;
							reservationCode = mealRequest.ReservationCode;
							break;
						}
					case nameof(TransferRequest):
						{
							collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<TransferRequest>(requestKey);
							TransferRequest TransferRequestModel = await this.FirebaseRestClientService.GetCollectionItem<TransferRequest>(collectionItemUrlPath);

							if (TransferRequestModel == null)
								return false;

							total = TransferRequestModel.Total;
							reservationCode = TransferRequestModel.ReservationCode;
							break;
						}
					default:
						throw new InvalidOperationException();
				}

				Reservation reservation = await this.ReservationService.GetReservation(reservationCode);

				var paymentIntentCreateOptions = new PaymentIntentCreateOptions
				{
					// convert the amount of £12.50 to pennies i.e. 1250
					Amount = (long)(decimal.Parse(total,
											new NumberFormatInfo()
											{ NumberDecimalSeparator = ".", NumberDecimalDigits = 2 }) * 100),
					Currency = "eur",
					PaymentMethodTypes = new List<string>
					{
						"card",
					},
					Description = !string.IsNullOrEmpty(reservation.RoomNumber.ToString()) ? $"Room Number:{reservation.RoomNumber.ToString()} {(string.IsNullOrEmpty(reservation.EMail.ToString()) ? "" : $" ({reservation.EMail})")} - {requestType}" : $"Email: {reservation.EMail} - {requestType}",
					// SetupFutureUsage = "off_session",
					StatementDescriptor = Constants.HotelName,
					PaymentMethod = paymentId,
					Confirm = true,
					ReturnUrl = $"http://{Utils.ApplicationDomain}/Checkouts/ReturnURLHandler/" + requestKey + "/" + requestType
				};

				StripeConfiguration.ApiKey = this.ApiConfiguration.Settings.StripeSettings.StripePrivateToken;
				PaymentIntentService stripeService = new PaymentIntentService();

				PaymentIntent intent = null;

				await this.PollyService.RetryControl<Exception>(async (context) =>
				{
					intent = await stripeService.CreateAsync(paymentIntentCreateOptions);

				}, this.ApiConfiguration.Settings.ApiSettings.PollyRetryCount, () =>
				{
					intent = null;
					return null;
				});

				if (intent == null)
					return false;

				var paymentRequestInfoObject = new PaymentRequest
				{
					userfirebasetoken = userFirebaseToken,
					requestkey = requestKey,
					requesttype = requestType,
					amount = total,
					installationId = installationId,
					email = reservation.EMail
				};

				this.StripeCache.Set(intent.Id, paymentRequestInfoObject);

				return true;
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		private async Task SendReceiptEmail(string email, string paymentId)
		{
			try
			{
				if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(paymentId))
					return;

				StripeConfiguration.ApiKey = this.ApiConfiguration.Settings.StripeSettings.StripePrivateToken;
				PaymentIntentService stripeService = new PaymentIntentService();

				PaymentIntent paymentIntent = await stripeService.GetAsync(paymentId);

				string receiptUrl = paymentIntent?.Invoice?.HostedInvoiceUrl;

				if (string.IsNullOrEmpty(paymentIntent?.Invoice?.HostedInvoiceUrl))
				{
					this.Logger.LogError($"Send Receipt Email Error to: {email} for paymentId:{paymentId} - HostedInvoiceUrl is null");
					return;
				}

				string mailBody = $"<html><head></head><body>Thank you! You can find you invoice <a href='{receiptUrl}'>here</a>.</body></html>";

				await this.Mailer.Send(Constants.HotelName, mailBody,Utils.ApplicationMailerFrom,email);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		public Task HandlePaymentWebHookCall(StripePaymentModel model)
		{
			//TODO:Move on from here!
			throw new NotImplementedException();
		}
	}
}
