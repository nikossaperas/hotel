using System;
using Api.Interfaces;
using Framework.Helpers;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;
using Framework.Models;
using Stripe;
using System.Globalization;
using Api.Configuration;
using Microsoft.Extensions.Options;
using Framework.Models.Stripe;
using Framework.Common;
using Newtonsoft.Json;
using Autofac.Features.Indexed;
using Framework.Interfaces;

namespace Api.Services.Stripe
{
	public class StripeService : MultitenantServiceBase, IStripeService
	{
		private IFirebaseAuthService FirebaseAuthService { get; set; }
		private IHttpRequestService HttpRequestService { get; set; }
		private IFirebaseRestClientService FirebaseRestClientService { get; set; }
		private ILogger<StripeService> Logger { get; set; }
		private IReservationService ReservationService { get; set; }
		private IPollyService PollyService { get; set; }
		private IInMemoryCache<PaymentRequest> StripeCache { get; set; }
		private IMailerService Mailer { get; set; }
		private IHotelServicesConfigurationService HotelServicesConfigurationService { get; set; }

		public StripeService(IHotelServicesConfigurationService hotelServicesConfigurationService,IMailerService mailer, IInMemoryCache<PaymentRequest> stripeCache, IPollyService pollyService, IReservationService reservationService, IFirebaseAuthService firebaseAuthService, IFirebaseRestClientService firebaseRestClientService, IHttpRequestService httpRequestService, ILogger<StripeService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
			this.FirebaseAuthService = firebaseAuthService;
			this.HttpRequestService = httpRequestService;
			this.FirebaseRestClientService = firebaseRestClientService;
			this.ReservationService = reservationService;
			this.PollyService = pollyService;
			this.StripeCache = stripeCache;
			this.Mailer = mailer;
			this.Logger = logger;
			this.HotelServicesConfigurationService = hotelServicesConfigurationService;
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
					case Enums.PaymentType.MealRequest:
						{
							collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<MealRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);
							MealRequest mealRequest = await this.FirebaseRestClientService.GetCollectionItem<MealRequest>(collectionItemUrlPath);

							if (mealRequest == null)
								return false;

							if (mealRequest.Status == Enums.MealRequestStatus.Paid)
								return false;

							total = mealRequest.Total;
							reservationCode = mealRequest.ReservationCode;
							break;
						}
					case Enums.PaymentType.TransferRequest:
						{
							collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<TransferRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),requestKey);
							TransferRequest transferRequestModel = await this.FirebaseRestClientService.GetCollectionItem<TransferRequest>(collectionItemUrlPath);

							if (transferRequestModel == null)
								return false;

							if (transferRequestModel.Status == Enums.TransferRequestStatus.Paid)
								return false;

							total = transferRequestModel.Total;
							reservationCode = transferRequestModel.ReservationCode;
							break;
						}
					default:
						throw new InvalidOperationException();
				}

				Reservation reservation = await this.ReservationService.GetReservation(reservationCode);

				PaymentIntentCreateOptions paymentIntentCreateOptions = new PaymentIntentCreateOptions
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
					Description = !string.IsNullOrEmpty(reservation.RoomNumber) ? $"Room Number:{reservation.RoomNumber} {(string.IsNullOrEmpty(reservation.EMail) ? "" : $" ({reservation.EMail})")} - {requestType}" : $"Email: {reservation.EMail} - {requestType}",
					// SetupFutureUsage = "off_session",
					StatementDescriptor = this.HotelServicesConfigurationService.GetHotelConstants().HotelName,
					PaymentMethod = paymentId,
					Confirm = true,
					ReturnUrl = $"http://{this.HotelServicesConfigurationService.GetHotelConstants().ApplicationDomain}/Checkouts/ReturnURLHandler/" + requestKey + "/" + requestType
				};

				StripeConfiguration.ApiKey = this.GetApiConfiguration().Settings.StripeSettings.StripePrivateToken;
				PaymentIntentService stripeService = new PaymentIntentService();

				PaymentIntent intent = null;

				await this.PollyService.RetryControl<Exception>(async (context) =>
				{
					intent = await stripeService.CreateAsync(paymentIntentCreateOptions);

				}, this.GetApiConfiguration().Settings.ApiSettings.PollyRetryCount, () =>
				{
					intent = null;
					return null;
				});

				if (intent == null)
					return false;

				PaymentRequest paymentRequestInfoObject = new PaymentRequest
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

				StripeConfiguration.ApiKey = this.GetApiConfiguration().Settings.StripeSettings.StripePrivateToken;
				PaymentIntentService stripeService = new PaymentIntentService();

				PaymentIntent paymentIntent = await stripeService.GetAsync(paymentId);

				string receiptUrl = paymentIntent?.Invoice?.HostedInvoiceUrl;

				if (string.IsNullOrEmpty(paymentIntent?.Invoice?.HostedInvoiceUrl))
				{
					this.Logger.LogError($"Send Receipt Email Error to: {email} for paymentId:{paymentId} - HostedInvoiceUrl is null");
					return;
				}

				string mailBody = $"<html><head></head><body>Thank you! You can find you invoice <a href='{receiptUrl}'>here</a>.</body></html>";

				await this.Mailer.Send(this.HotelServicesConfigurationService.GetHotelConstants().HotelName, mailBody, this.HotelServicesConfigurationService.GetHotelConstants().ApplicationMailerFrom, email);
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}

		public async Task HandlePaymentWebHookCall(StripePaymentModel model)
		{
			try
			{
				string paymentId = model.data.@object.id;
				PaymentRequest paymentRequest = this.StripeCache.Get(paymentId);

				if (paymentRequest == null)
					throw new InvalidOperationException();

				string webHookContent = String.Empty;
				int UpdatedStatus = -1;
				string redirectURL = "";

				StripeConfiguration.ApiKey = this.GetApiConfiguration().Settings.StripeSettings.StripePrivateToken;
				PaymentIntentService paymentService = new PaymentIntentService();
				PaymentIntent paymentIntent = null;

				await this.PollyService.RetryForeverWithTimeoutControl<Exception>(async (cntx) =>
				{

					paymentIntent = await paymentService.GetAsync(paymentId);
					if (paymentIntent != null && model.type == "payment_intent.created" && paymentIntent.Status == "processing")
					{
						paymentIntent = null;
						this.Logger.LogError("Retry getting processing intent");
						throw new Exception();
					}

				}, this.GetApiConfiguration().Settings.ApiSettings.PollyRetryDurationInMinutes,
				onFailure: () =>
				{
					paymentIntent = null;
					this.Logger.LogError("Error Getting Payment Intent in non Processing Status Failed after 3 minutes");
					return Task.CompletedTask;
				});

				if (paymentIntent == null)
					return;

				webHookContent = JsonConvert.SerializeObject(paymentIntent);

				this.Logger.LogInformation($"Got status {paymentIntent.Status} for payment Id {paymentId}");

				if (model.type == "payment_intent.created")
				{
					if (paymentIntent.Status == "processing")
					{
						this.Logger.LogError("Intent in Processing Status - after 3 minutes");
						return;
					}
					else
					{
						if (paymentIntent.Status == "requires_action")
						{
							redirectURL = paymentIntent.NextAction?.RedirectToUrl?.Url;
							if (string.IsNullOrWhiteSpace(redirectURL))
							{
								this.Logger.LogError($"redirectURL is empty on paymentId :{paymentId}");
								UpdatedStatus = (int)Enums.PaymentStatus.PaymentFailed;
							}
							else
							{
								UpdatedStatus = (int)Enums.PaymentStatus.PaymentActionRequired;
							}
						}
						else
						{
							this.Logger.LogError("Intent in unhandled Status:" + paymentIntent.Status);
							return;
						}
					}
				}
				else if (model.type == "payment_intent.succeeded")
				{
					UpdatedStatus = (int)Enums.PaymentStatus.Paid;
				}
				else if (model.type == "payment_intent.payment_failed")
				{
					UpdatedStatus = (int)Enums.PaymentStatus.PaymentFailed;
				}
				else if (model.type == "payment_intent.canceled")
				{
					UpdatedStatus = (int)Enums.PaymentStatus.PaymentFailed;
				}

				string collectionItemUrlPath;
				string inProgressKey = null;
				switch (paymentRequest.requesttype)
				{
					case nameof(MealRequest):
						{
							collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<MealRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),paymentRequest.requestkey);
							break;
						}
					case nameof(TransferRequest):
						{
							collectionItemUrlPath = Utils.GetFirebaseCollectionItemPath<TransferRequest>(this.HotelServicesConfigurationService.GetHotelConstants(),paymentRequest.requestkey);
							if (UpdatedStatus == (int)Enums.PaymentStatus.Paid)
							{
								string jsonString = JsonConvert.SerializeObject(new TransferInProgressRequest{ServiceRequestKey = paymentRequest.requestkey});
								try
								{
									inProgressKey = await this.FirebaseRestClientService.CreateCollectionItem<TransferInProgressRequest>(Utils.GetFirebaseCollectionPath<TransferInProgressRequest>(this.HotelServicesConfigurationService.GetHotelConstants()), jsonString);
								}
								catch (Exception ex)
								{
									this.Logger.LogError("Unable to get InProgress key:" + ex.Message);
								}
							}
							break;
						}
					default:
						{
							throw new InvalidOperationException();
						}
				}

				//Patch the new Status 
				string jsonUpdatedStatusPatch = "{"
				                             +
				                             $"\"Status\":{UpdatedStatus}"
				                             +
				                             $",\"InstallationId_Status\":\"{paymentRequest.installationId}_{UpdatedStatus}\""
				                             +
				                             $",\"PaymentMethod\":\"{Enums.PaymentMethods.CreditCard}\""
				                             +
				                             $"{(!string.IsNullOrEmpty(redirectURL) ? $",\"Payment3DSecureRedirectUrl\":\"{redirectURL}\"" : "")}"
				                             +
				                             $"{(!string.IsNullOrEmpty(inProgressKey) ? $",\"InProgressKey\":\"{inProgressKey}\"" : "")}"
				                             +
				                             "}";


				await this.FirebaseRestClientService.UpdateCollectionItem(collectionItemUrlPath, jsonUpdatedStatusPatch);

				//Patch the payment info
				string paymentInfoJson = JsonConvert.SerializeObject(new StripePaymentFirebaseObject
				{
					PaymentInfo = new StripePaymentFirebaseWrapperObject
					{
						WebHookContent = webHookContent
					}
				});

				await this.FirebaseRestClientService.UpdateCollectionItem(collectionItemUrlPath, paymentInfoJson);

				if (UpdatedStatus == (int)Enums.PaymentStatus.Paid)
				{
					_ = Task.Run(async () =>
					 {
						 await SendReceiptEmail(paymentIntent?.ReceiptEmail, paymentId);
					 });
				}
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
			}
		}
	}
}
