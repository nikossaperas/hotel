using CoreGraphics;
using Firebase.Database;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter;
using Microsoft.AppCenter.Crashes;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Models;
using Framework.Interfaces;
using Hotel.iOS.Factories;
using Framework.Helpers;

namespace Hotel.iOS
{
	public partial class PaymentViewController : AbstractViewController
	{
		public string RequestKey { get; set; }
		public string RequestType { get; set; }
		public string FirebaseUserToken { get; set; }
		public string ClosePaymentAfterResponse { get; set; }

		private DatabaseQuery FirebaseGetRequestsQuery { get; set; }

		private DatabaseReference FirebaseStatusDatabaseReference { get; set; }
		private nuint? FirebaseStatusObserver { get; set; }

		private IRequestModel RequestModel;
		private CustomAlertViewController PaymentDialog { get; set; }

		private IDisposable clickObservable;
		private AtomicBoolean PaymentInProgress { get; set; }
		private CustomWebViewController WebViewController { get; set; }

        private TTGSnackbar MessageSnackBar { get; set; }

		public PaymentViewController(IntPtr handle) : base(handle)
		{
		}

		public override void ViewDidLoad()
		{
			base.ViewDidLoad();
			Initialize();
		}

		public override void ViewWillAppear(bool animated)
		{
			base.ViewWillAppear(animated);

			this.NavigationController.NavigationBar.Hidden = false;
			if (this.NavigationController.NavigationBar.TopItem != null)
			{
				this.NavigationController.NavigationBar.TopItem.Title = "Back";
			}

			InitializePaymentFlow();

			BindSubscriptions();
		}

		public override void BindSubscriptions()
		{
			PaymentInProgress = PaymentInProgress ?? new AtomicBoolean(false);

			clickObservable?.Dispose();
			clickObservable = Observable.FromEventPattern(
					handler => this.PayUIButton.TouchUpInside += handler,
					handler => this.PayUIButton.TouchUpInside -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.Select(x => Observable.FromAsync(async () => { await SubmitPayment(); }))
				.Concat()
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe();


			CardNumberUITextFiled.EditingChanged += CardNumberUITextFiled_EditingChanged;
			CardExpirationMonthYearUITextField.EditingChanged += CardExpirationMonthYearUITextField_EditingChanged;
			CardCVVUITextFiled.EditingChanged += CardCVVUITextFiled_EditingChanged;

			base.BindSubscriptions();
		}

		private void CardCVVUITextFiled_EditingChanged(object sender, EventArgs e)
		{
			CardCVVUITextFiled.Text = FormatCVV(CardCVVUITextFiled.Text);

			if (CardCVVUITextFiled.Text.Length == 3)
			{
				CardCVVUITextFiled.ResignFirstResponder();
			}
		}

		private void CardExpirationMonthYearUITextField_EditingChanged(object sender, EventArgs e)
		{
			//Getting the cursor current position
			int? currentCursorPosition = null;
			if (CardExpirationMonthYearUITextField.SelectedTextRange != null)
			{
				currentCursorPosition = (int)CardExpirationMonthYearUITextField.GetOffsetFromPosition(CardExpirationMonthYearUITextField.BeginningOfDocument, CardExpirationMonthYearUITextField.SelectedTextRange.Start);
			}

			CardExpirationMonthYearUITextField.Text = FormatExpirationMonthYear(CardExpirationMonthYearUITextField.Text);
			
			//Assigning the cursor to the correct position
			if (currentCursorPosition != null)
			{
				if ((currentCursorPosition - 1) > 0 && (currentCursorPosition - 1) < CardExpirationMonthYearUITextField.Text.Length && CardExpirationMonthYearUITextField.Text[(int)currentCursorPosition - 1] == '/')
					currentCursorPosition++;

				if (currentCursorPosition <= CardExpirationMonthYearUITextField.Text.Length)
				{
					var newPosition = CardExpirationMonthYearUITextField.GetPosition(CardExpirationMonthYearUITextField.BeginningOfDocument, (int)currentCursorPosition);
					if (newPosition != null)
					{
						CardExpirationMonthYearUITextField.SelectedTextRange = CardExpirationMonthYearUITextField.GetTextRange(newPosition, newPosition);
					}
				}
			}

			if (CardExpirationMonthYearUITextField.Text.Length == 5)
			{
				CardExpirationMonthYearUITextField.ResignFirstResponder();
			}
		}

		private void CardNumberUITextFiled_EditingChanged(object sender, EventArgs e)
		{
			//Getting the cursor current position
			int? currentCursorPosition = null;
			if (CardNumberUITextFiled.SelectedTextRange != null)
			{
				currentCursorPosition = (int)CardNumberUITextFiled.GetOffsetFromPosition(CardNumberUITextFiled.BeginningOfDocument, CardNumberUITextFiled.SelectedTextRange.Start);
			}

			CardNumberUITextFiled.Text = FormatCreditCardNumber(CardNumberUITextFiled.Text);
			
			//Assigning the cursor to the previous position
			if (currentCursorPosition != null)
			{
				if ((currentCursorPosition - 1) > 0 && (currentCursorPosition - 1) < CardNumberUITextFiled.Text.Length && CardNumberUITextFiled.Text[(int)currentCursorPosition - 1] == ' ')
					currentCursorPosition++;

				if (currentCursorPosition <= CardNumberUITextFiled.Text.Length)
				{
					var newPosition = CardNumberUITextFiled.GetPosition(CardNumberUITextFiled.BeginningOfDocument, (int)currentCursorPosition);
					if (newPosition != null)
					{
						CardNumberUITextFiled.SelectedTextRange = CardNumberUITextFiled.GetTextRange(newPosition, newPosition);
					}
				}
			}

			if (CardNumberUITextFiled.Text.Length == 19)
			{
				CardNumberUITextFiled.ResignFirstResponder();
			}
		}

		private async Task SubmitPayment()
		{
			if (PaymentInProgress.GetAndSet(true))
			{
				return;
			}

			if (!ValidPaymentForm())
			{
				ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.InvalidPaymentErrorMessage);
				return;
			}
			else
			{
				ShowLoader();
				DisablePaymentButton();
				DisablePaymentForm();

				var cardNumber = CardNumberUITextFiled.Text;
				var cardExpirationMonthYear = CardExpirationMonthYearUITextField.Text;
				var cardCVV = CardCVVUITextFiled.Text;

				_ = Task.Run(async () =>
				{
					var stripePaymentId = await CreatePaymentOnStripe(cardNumber, cardExpirationMonthYear, cardCVV);

					if (string.IsNullOrWhiteSpace(stripePaymentId))
					{
						InvokeOnMainThread(() =>
						{
							ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
							HideLoader();
							EnablePaymentForm();
							PaymentInProgress.Set(false);
						});
					}
					else
					{
						var submitPaymentSuccess = await SubmitPayment(stripePaymentId);
						if (!submitPaymentSuccess)
						{
							InvokeOnMainThread(() =>
							{
								ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
								HideLoader();
								EnablePaymentForm();
								PaymentInProgress.Set(false);
							});
						}
					}
				});
			}

			await Task.CompletedTask;
		}

		public override void DisposeSubscriptions()
		{
			this.FirebaseGetRequestsQuery?.RemoveAllObservers();
			this.FirebaseGetRequestsQuery = null;

			this.FirebaseStatusDatabaseReference?.RemoveAllObservers();
			this.FirebaseStatusDatabaseReference = null;
			this.FirebaseStatusObserver = null;

			this.PaymentDialog?.DismissViewController(false, null);
			this.PaymentDialog = null;

			clickObservable?.Dispose();
			clickObservable = null;

			CardNumberUITextFiled.EditingChanged -= CardNumberUITextFiled_EditingChanged;
			CardExpirationMonthYearUITextField.EditingChanged -= CardExpirationMonthYearUITextField_EditingChanged;
			CardCVVUITextFiled.EditingChanged -= CardCVVUITextFiled_EditingChanged;

			PaymentUIActivityIndicatorView.StopAnimating();

			this.MessageSnackBar?.Dismiss();
			this.MessageSnackBar = null;

			base.DisposeSubscriptions();
		}

		public override void ViewDidDisappear(bool animated)
		{
			base.ViewDidDisappear(animated);
			DisposeSubscriptions();
		}

		public override void Activated()
		{
			InitializePaymentFlow();
			BindSubscriptions();
			base.Activated();
		}

		public override void DeActivated()
		{
			DisposeSubscriptions();
			base.DeActivated();
		}

		private void Initialize()
		{
			//Things that will run only once!

			CardNumberUITextFiled.LeftViewMode = UITextFieldViewMode.Always;
			var cardNumberImageView = new UIImageView{Image = UIImage.FromBundle("CreditCardFront"), Frame = new CGRect(5, 0, 42, 42)};
			var cardNumberLeftContainerView = new UIView(new CGRect(10, 0, 42, 42));
			cardNumberLeftContainerView.AddSubview(cardNumberImageView);
			CardNumberUITextFiled.LeftView = cardNumberLeftContainerView;

			CardExpirationMonthYearUITextField.LeftViewMode = UITextFieldViewMode.Always;
			var CardExpirationMonthYearImageView = new UIImageView{Image = UIImage.FromBundle("CreditCardExpirationDate"), Frame = new CGRect(5, 0, 42, 42)};
			var CardExpirationMonthYearLeftContainerView = new UIView(new CGRect(10, 0, 42, 42));
			CardExpirationMonthYearLeftContainerView.AddSubview(CardExpirationMonthYearImageView);
			CardExpirationMonthYearUITextField.LeftView = CardExpirationMonthYearLeftContainerView;

			CardCVVUITextFiled.LeftViewMode = UITextFieldViewMode.Always;
			var CardCVVImageView = new UIImageView{Image = UIImage.FromBundle("CreditCardCVV"), Frame = new CGRect(5, 0, 42, 42)};
			var CardCVVLeftContainerView = new UIView(new CGRect(10, 0, 42, 42));
			CardCVVLeftContainerView.AddSubview(CardCVVImageView);
			CardCVVUITextFiled.LeftView = CardCVVLeftContainerView;
		}

		private void InitializePaymentFlow()
		{
			DisablePaymentButton();
			GetRequestFromFirebase();
		}

		private void EnablePaymentForm()
		{
			CardNumberUITextFiled.UserInteractionEnabled = true;
			CardExpirationMonthYearUITextField.UserInteractionEnabled = true;
			CardCVVUITextFiled.UserInteractionEnabled = true;
		}

		private void DisablePaymentForm()
		{
			CardNumberUITextFiled.UserInteractionEnabled = false;
			CardExpirationMonthYearUITextField.UserInteractionEnabled = false;
			CardCVVUITextFiled.UserInteractionEnabled = false;
		}

		private void DisablePaymentButton()
		{
			PayUIButton.Enabled = false;
			PayUIButton.Alpha = (nfloat)0.5;
		}

		private void ShowLoader()
		{
			PaymentUIActivityIndicatorView.Hidden = false;
			PaymentUIActivityIndicatorView.StartAnimating();
		}

		private void HideLoader()
		{
			PaymentUIActivityIndicatorView.Hidden = true;
			PaymentUIActivityIndicatorView.StopAnimating();
		}

		private void EnablePaymentButton()
		{
			PayUIButton.Enabled = true;
			PayUIButton.Alpha = (nfloat)1.0;
		}

		public void GetRequestFromFirebase()
		{
			this.FirebaseGetRequestsQuery?.RemoveAllObservers();

			if (this.RequestType == Enums.PaymentType.TransferRequest.ToString())
			{
				this.FirebaseGetRequestsQuery = ServicesProvider.FirebaseClient.Instance
					.GetReferenceFromUrl(Utils.GetServiceRequestUrl<TransferRequest>()).GetChild(RequestKey);

				this.FirebaseGetRequestsQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
				{
					if (snapshot == null)
					{
						HideLoader();
						DisablePaymentButton();
						ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
					}
					else
					{
						HandleTransferRequestItemResponse(TransferRequestModelsFactory.FromSnapshot(snapshot));
					}
				});
			}
			else if (this.RequestType == Enums.PaymentType.MealRequest.ToString())
			{
				this.FirebaseGetRequestsQuery = ServicesProvider.FirebaseClient.Instance
					.GetReferenceFromUrl(Utils.GetServiceRequestUrl<MealRequest>()).GetChild(RequestKey);

				this.FirebaseGetRequestsQuery.ObserveSingleEvent(DataEventType.Value, (snapshot) =>
				{
					if (snapshot == null)
					{
						HideLoader();
						DisablePaymentButton();
						ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
					}
					else
					{
						HandleMealRequestItemResponse(MealRequestModelsFactory.FromSnapshot(snapshot));
					}
				});

			}
		}

		public void HandleMealRequestItemResponse(MealRequest mealRequest)
        {
			this.RequestModel = mealRequest;

			//Determine what to do based on item Status
			var currentStatus = mealRequest.Status;

			if (currentStatus == Enums.MealRequestStatus.Accepted)
			{
				//Subscribe to Firebase to listen for updates on the Meal Request				
				if (this.FirebaseStatusDatabaseReference != null && this.FirebaseStatusObserver != null)
				{
					this.FirebaseStatusDatabaseReference.RemoveObserver((nuint)this.FirebaseStatusObserver);
				}

				this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<MealRequest>()).GetChild(mealRequest.Key).GetChild("Status");

				this.FirebaseStatusObserver = this.FirebaseStatusDatabaseReference.ObserveEvent(DataEventType.Value, snapshot =>
				{
					var mealRequestModel = this.RequestModel as MealRequest;
					if (mealRequestModel != null)
					{
						mealRequestModel.Status = (Enums.MealRequestStatus)int.Parse(snapshot.GetValue().ToString());
						HandleMealRequestStatusChangeOnPayment(newStatus: snapshot.GetValue().ToString(), key: mealRequestModel.Key);
					}
				});

				TotalCostUILabel.Text = "Total Cost: " + mealRequest.Total + " €";
				if (!PaymentInProgress.Get())
				{
					HideLoader();
					EnablePaymentButton();
					EnablePaymentForm();
				}
				else
				{
					ShowLoader();
					DisablePaymentButton();
					DisablePaymentForm();
				}
			}
			else if (currentStatus == Enums.MealRequestStatus.PaymentActionRequired)
			{
				TotalCostUILabel.Text = "Total Cost: " + mealRequest.Total + " €";
				ShowLoader();
				DisablePaymentButton();
				DisablePaymentForm();

				var redirectTo = mealRequest.Payment3DSecureRedirectUrl;
				if (!string.IsNullOrWhiteSpace(redirectTo))
				{
					this.WebViewController?.DismissViewController(false, null);
					this.WebViewController = CustomWebViewController.Create();
					this.WebViewController?.Show(redirectTo);

					this.MessageSnackBar?.Dismiss();
					this.MessageSnackBar = new TTGSnackbar(iOSConstants.ThreeDSecureinProgress)
					{
						Duration = TimeSpan.FromSeconds(8),
						BottomMargin = UIHelpers.GetSnackBarBottomMargin()
					};
					this.MessageSnackBar.Show();
				}
				else
				{
					HideLoader();
					EnablePaymentForm();
					EnablePaymentButton();
					ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
				}
			}
			else if (currentStatus == Enums.MealRequestStatus.Paid)
			{
				this.MessageSnackBar?.Dismiss();
				this.MessageSnackBar = new TTGSnackbar("The Restaurant's stuff will prepare your order!")
				{
					Duration = TimeSpan.FromSeconds(8),
					BottomMargin = UIHelpers.GetSnackBarBottomMargin()
				};
				this.MessageSnackBar.Show();
			}
			else
			{
				HideLoader();
				EnablePaymentForm();
				EnablePaymentButton();
				ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
			}

		}

		public void HandleTransferRequestItemResponse(TransferRequest transferRequest)
		{
			this.RequestModel = transferRequest;

			//Determine what to do based on item Status
			var currentStatus = transferRequest.Status;

			if (currentStatus == Enums.TransferRequestStatus.Accepted)
			{
				//Subscribe to Firebase to listen for updates on the Transfer Request				
				if (this.FirebaseStatusDatabaseReference != null && this.FirebaseStatusObserver != null)
				{
					this.FirebaseStatusDatabaseReference.RemoveObserver((nuint)this.FirebaseStatusObserver);
				}

				this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Framework.Helpers.Utils.GetServiceRequestUrl<TransferRequest>()).GetChild(transferRequest.Key).GetChild("Status");

				this.FirebaseStatusObserver = this.FirebaseStatusDatabaseReference.ObserveEvent(DataEventType.Value, snapshot =>
				{
					var transferRequestModel = this.RequestModel as TransferRequest;
					if (transferRequestModel != null)
					{
						transferRequestModel.Status = (Enums.TransferRequestStatus)int.Parse(snapshot.GetValue().ToString());
						HandleTransferRequestStatusChangeOnPayment(newStatus: snapshot.GetValue().ToString(), key: transferRequestModel.Key);
					}
				});

				TotalCostUILabel.Text = "Total Cost: " + transferRequest.Total + " €";
				if (!PaymentInProgress.Get())
				{
					HideLoader();
					EnablePaymentButton();
					EnablePaymentForm();
				}
				else
				{
					ShowLoader();
					DisablePaymentButton();
					DisablePaymentForm();
				}
			}
			else if (currentStatus == Enums.TransferRequestStatus.PaymentActionRequired)
			{
				TotalCostUILabel.Text = "Total Cost: " + transferRequest.Total + " €";
				ShowLoader();
				DisablePaymentButton();
				DisablePaymentForm();

				var redirectTo = transferRequest.Payment3DSecureRedirectUrl;
				if (!string.IsNullOrWhiteSpace(redirectTo))
				{	
					this.WebViewController?.DismissViewController(false, null);
					this.WebViewController = CustomWebViewController.Create();
					this.WebViewController?.Show(redirectTo);

					this.MessageSnackBar?.Dismiss();
					this.MessageSnackBar = new TTGSnackbar(iOSConstants.ThreeDSecureinProgress)
					{
						Duration = TimeSpan.FromSeconds(8),
						BottomMargin = UIHelpers.GetSnackBarBottomMargin()
					};
					this.MessageSnackBar.Show();
				}
				else
				{
					HideLoader();
					EnablePaymentForm();
					EnablePaymentButton();
					ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
				}
			}
			else if (currentStatus == Enums.TransferRequestStatus.Paid)
			{
				GoToTransferInProgressViewController();
			}
			else
			{
				HideLoader();
				EnablePaymentForm();
				EnablePaymentButton();
				ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
			}
		}

		public void HandleMealRequestStatusChangeOnPayment(string newStatus, string key)
		{
			var status = int.Parse(newStatus);

			if (status == (int)Enums.MealRequestStatus.Paid)
			{
				this.WebViewController?.DismissViewController(false, null);

				this.FirebaseStatusDatabaseReference?.RemoveAllObservers();
				this.FirebaseStatusDatabaseReference = null;

				string message = bool.Parse(this.ClosePaymentAfterResponse) ? iOSConstants.YouWillBeNotifiedForYourUpcomingMealRequest : iOSConstants.MealRequestPaymentSuccess;

				this.PaymentDialog?.DismissViewController(false, null);
				this.PaymentDialog = CustomAlertViewController.Create();
				this.PaymentDialog.Show(message, "OK", string.Empty, "payment_success", new MessageDialogListener(this, paymentFailed: false), false);

				HideLoader();
				DisablePaymentButton();
				DisablePaymentForm();
			}
			else if (status == (int)Enums.MealRequestStatus.PaymentActionRequired)
			{
				GetRequestFromFirebase();
			}
			else if (status == (int)Enums.MealRequestStatus.PaymentFailed)
			{
				this.WebViewController?.DismissViewController(false, null);
				this.PaymentDialog?.DismissViewController(false, null);
				this.PaymentDialog = CustomAlertViewController.Create();
				this.PaymentDialog.Show(iOSConstants.PaymentFailed, "OK", string.Empty, "error", new MessageDialogListener(this, paymentFailed: true), true);

				HideLoader();
				PaymentInProgress.Set(false);
				EnablePaymentButton();
				EnablePaymentForm();
			}
		}

		public void HandleTransferRequestStatusChangeOnPayment(string newStatus, string key)
		{
			var status = int.Parse(newStatus);

			if (status == (int)Enums.TransferRequestStatus.Paid)
			{
				this.WebViewController?.DismissViewController(false, null);

				this.FirebaseStatusDatabaseReference?.RemoveAllObservers();
				this.FirebaseStatusDatabaseReference = null;

				string message = bool.Parse(this.ClosePaymentAfterResponse) ? iOSConstants.YouWillBeNotifiedForYourUpcomingTransferRequest: iOSConstants.YourDriverWillStartDrivingShortly;

				this.PaymentDialog?.DismissViewController(false, null);
				this.PaymentDialog = CustomAlertViewController.Create();
				this.PaymentDialog.Show(message, "OK", string.Empty,"payment_success", new MessageDialogListener(this, paymentFailed: false), false);

				HideLoader();
				DisablePaymentButton();
				DisablePaymentForm();
			}
			else if (status == (int)Enums.TransferRequestStatus.PaymentActionRequired)
			{
				GetRequestFromFirebase();
			}
			else if (status == (int)Enums.TransferRequestStatus.PaymentFailed)
			{
				this.WebViewController?.DismissViewController(false, null);
				this.PaymentDialog?.DismissViewController(false, null);
				this.PaymentDialog = CustomAlertViewController.Create();
				this.PaymentDialog.Show(iOSConstants.PaymentFailed, "OK", string.Empty,"error", new MessageDialogListener(this, paymentFailed: true), true);

				HideLoader();
				PaymentInProgress.Set(false);
				EnablePaymentButton();
				EnablePaymentForm();
			}
		}

		public void HandleMessageDialogSelection(bool paymentFailed)
		{
			if (paymentFailed || bool.Parse(ClosePaymentAfterResponse))
			{	
				(UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
			}
			else
			{
				if (this.RequestType == Enums.PaymentType.MealRequest.ToString())
				{
					ServicesProvider.MealRequestBasket.ClearBasket();
					(UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
				}
				else
				{
					//Remove the payment view controller from the stack
					(UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);

					//TODO:ON FUTURE RELEASE REMOVE THIS!!
					//GoToTransferInProgressViewController();
				}
			}
		}

		private void GoToTransferInProgressViewController()
		{
			//goto TransferInProgressViewController
			if (!((UIApplication.SharedApplication.Delegate as AppDelegate)?.Window?.RootViewController is MainController mainController))
				return;

			var servicesUiNavigationController = mainController.ViewControllers.ToList().FirstOrDefault(controller => controller.Title == iOSEnums.NavigationControllers.ServicesUINavigationController.ToString());
			var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.TransferInProgressViewController.ToString());

			if (!(targetViewController is TransferInProgressViewController transferInProgressViewController))
				return;

			transferInProgressViewController.CurrentTransferInProgressKey = this.RequestKey;

			(servicesUiNavigationController as UINavigationController)?.PushViewController(transferInProgressViewController, true);
		}

		private string FormatCreditCardNumber(string input)
		{
			var result = iOSUtils.RemoveSpecialCharactersFromString(input).Replace(" ", "");

			switch (result.Length)
			{
				case 0:
					result = "";
					break;
				case 1:
				case 2:
				case 3:
				case 4:
					result = $"{result.Substring(0, result.Length)}";
					break;
				case 5:
				case 6:
				case 7:
				case 8:
					result = $"{result.Substring(0, 4)} {result.Substring(4, result.Length - 4)}";
					break;
				case 9:
				case 10:
				case 11:
				case 12:
					result = $"{result.Substring(0, 4)} {result.Substring(4, 4)} {result.Substring(8, result.Length - 8)}";
					break;
				case 13:
				case 14:
				case 15:
				case 16:
					result = $"{result.Substring(0, 4)} {result.Substring(4, 4)} {result.Substring(8, 4)} {result.Substring(12, result.Length - 12)}";
					break;
				default:
					result = result.Substring(0, 19);
					break;
			}

			return result;
		}

		private string FormatExpirationMonthYear(string input)
		{
			var result = iOSUtils.RemoveSpecialCharactersFromString(input).Replace("/", "");
			
			switch (result.Length)
			{
				case 0:
					result = "";
					break;
				case 1:
				case 2:
					result = $"{result.Substring(0, result.Length)}";
					break;
				case 3:
				case 4:
					result = $"{result.Substring(0, 2)}/{result.Substring(2, result.Length - 2)}";
					break;
				default:
					result = result.Substring(0, 5);
					break;
			}

			return result;
		}

		private string FormatCVV(string input)
		{
			var result = iOSUtils.RemoveSpecialCharactersFromString(input);

			if (result.Length > 3)
				result = result.Substring(0, 3);

			return result;
		}

		private async Task<string> CreatePaymentOnStripe(string cardNumber, string cardExpirationMonthYear, string cardCVV)
		{
			try
			{
				StripeConfiguration.ApiKey = await SecureStorage.GetAsync("StripePublicToken");

				var pms = new PaymentMethodService();
				var paymentMethodCreateOptions = new PaymentMethodCreateOptions
				{
					Card = new PaymentMethodCardOptions
					{
						Number = cardNumber.Replace(" ", "").Trim(),
						Cvc = cardCVV.Trim(),
						ExpMonth = long.Parse(cardExpirationMonthYear.Split('/')[0]),
						ExpYear = long.Parse(cardExpirationMonthYear.Split('/')[1])
					},
					Type = "card"
				};

				PaymentMethod pm = await pms.CreateAsync(paymentMethodCreateOptions);

				return pm.Id;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
			return null;
		}

		private async Task<bool> SubmitPayment(string paymentId)
		{
			try
			{				
				var headers = new Dictionary<string, string>();
				headers.Add("ServerAPIToken", (await SecureStorage.GetAsync("ServerAPIToken")).ToString());
				var firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
				headers.Add("FirebaseUserToken", firebaseUserToken);

				var installationId = (await AppCenter.GetInstallIdAsync()).ToString();

				var jsonResult = await iOS.Helpers.iOSUtils.GetJson(Urls.GetSubmitPaymentUrl(RequestKey, RequestType, installationId, paymentId), (new CancellationTokenSource()).Token, headers);
				if (string.IsNullOrWhiteSpace(jsonResult))
					return false;

				if (bool.TryParse(jsonResult, out bool result))
				{
					return result;
				}
				return false;
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
				return false;
			}
		}

		private bool ValidPaymentForm()
		{
			//Credit Card Number Validation
			var cardNumber = CardNumberUITextFiled.Text.Replace(" ", "").Trim();
			if (cardNumber.Length != 16 || cardNumber.ToCharArray().ToList().Any(c => !char.IsDigit(c)))
			{
				return false;
			}

			//Credit Card Expiration Date Validation
			if (CardExpirationMonthYearUITextField.Text.Split("/").Length != 2)
			{
				return false;
			}

			var expirationDateMonth = CardExpirationMonthYearUITextField.Text.Replace("/", "").Trim();
			if (expirationDateMonth.ToCharArray().Length != 4 || expirationDateMonth.ToCharArray().ToList().Any(c => !char.IsDigit(c)))
			{
				return false;
			}

			var cardCVV = CardCVVUITextFiled.Text.Trim();
			if (cardCVV.ToCharArray().Length != 3 || cardCVV.ToCharArray().ToList().Any(c => !char.IsDigit(c)))
			{
				return false;
			}

			return true;
		}

		private class MessageDialogListener : IOnClickListener
		{
			private readonly WeakReference<PaymentViewController> WeakPaymentViewController;
			private bool PaymentFailed { get; }

			public MessageDialogListener(PaymentViewController paymentViewController, bool paymentFailed)
			{
				this.WeakPaymentViewController = new WeakReference<PaymentViewController>(paymentViewController);
				this.PaymentFailed = paymentFailed;
			}

			public void OnClick(object input)
			{
				this.WeakPaymentViewController.TryGetTarget(out PaymentViewController paymentViewController);
				paymentViewController?.HandleMessageDialogSelection(this.PaymentFailed);
			}
		}
	}
}