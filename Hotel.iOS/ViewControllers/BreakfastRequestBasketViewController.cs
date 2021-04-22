using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Listeners;
using Microsoft.AppCenter.Analytics;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;
using Hotel.iOS.Factories;
using Firebase.Database;
using System.Reactive.Subjects;

namespace Hotel.iOS
{
	public partial class BreakfastRequestBasketViewController : AbstractViewController, INotesViewCotroller
	{
		private CancellationTokenSource GetMenuCTS { get; set; }
		private TTGSnackbar MessageSnackBar { get; set; }
		private IDisposable BasketSubscription { get; set; }
		private BreakfastRequest BreakfastRequest { get; set; }
		private NotesViewController NotesViewController { get; set; }
		private ClickRegulator SubmitButtonRequlator {get;set;}
		private int BreakfastRequestNoPartnerResponseElapsedTime = default(int);

		private DatabaseReference FirebaseStatusDatabaseReference { get; set; }
		public Subject<BreakfastRequest> ServiceRequestSubject { get; set; }
		private IObservable<BasicServiceRequest> ServiceRequestObservable { get; set; }
		private IDisposable ServiceRequestSubscription { get; set; }

		public BreakfastRequestBasketViewController (IntPtr handle) : base (handle)
		{

		}

		public override void ViewDidLoad()
		{
			base.ViewDidLoad();
			Initialize();
		}

		private void Initialize()
		{
			this.SubmitBreakfastRequestButton.Layer.CornerRadius = 4;
		}

		public override void ViewWillAppear(bool animated)
		{
			base.ViewWillAppear(animated);

			this.Title = "Breakfast Request";
			this.NavigationController.NavigationBar.Hidden = false;

			BindSubscriptions();
			InitFlow();
		}

		public override void ViewWillDisappear(bool animated)
		{
			base.ViewWillDisappear(animated);
			DisposeSubscriptions();
			this.View.DisposeEx();
		}

		private void InitFlow()
		{
			this.BreakfastRequestBasketTableViewLoadingActivityIndicator.Hidden = false;
			this.BreakfastRequestBasketTableViewLoadingActivityIndicator.StartAnimating();

			this.SubmitBreakfastRequestActivityIndicator.Hidden = true;

			//Make an async call to get the breakfast menu model from the server
			Task.Run(async () => {

				this.GetMenuCTS = new CancellationTokenSource();
				string jsonResult = await iOSUtils.GetJson(Urls.GetBreakfastMenuUrl(), this.GetMenuCTS.Token, null);
				if (!string.IsNullOrEmpty(jsonResult))
				{
					BreakfastMenu breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(jsonResult);
					InvokeOnMainThread(() => {
						HandleBreakfstMenuModel(breakfastMenuModel, null);
					});
				}
				else
				{
					InvokeOnMainThread(() => {
						HandleBreakfstMenuModel(null, iOSConstants.GeneralErrorMessage);
					});
				}
			});
		}

		public void HandleBreakfstMenuModel(BreakfastMenu menu, string message)
        {
			this.BreakfastRequestBasketTableViewLoadingActivityIndicator.StopAnimating();
			this.BreakfastRequestBasketTableViewLoadingActivityIndicator.Hidden = true;

			if (menu != null)
			{
				ServicesProvider.BreakfastRequestBasket.SetMenuModel(menu.ToBreakfastMenuItemFlatModels(), menu.Version);
				ServicesProvider.BreakfastRequestBasket.UpdateBasketItemsFromLatestMenu();

				this.BreakfastRequestBasketTableView.Source = new BreakfastRequestBasketTableViewSource();
				this.BreakfastRequestBasketTableView.ReloadData();				
			}
			else
			{
				//Show Snackbar!
				this.MessageSnackBar = new TTGSnackbar(string.IsNullOrEmpty(message)?iOSConstants.GeneralErrorMessage:message)
				{
					Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds),
					BottomMargin = UIHelpers.GetSnackBarBottomMargin()
				};
				this.MessageSnackBar.Show();
			}
		}

		public override void BindSubscriptions()
		{
			this.BasketSubscription?.Dispose();
			this.BasketSubscription = ServicesProvider.BreakfastRequestBasket.GetObservable().
			 SubscribeOn(TaskPoolScheduler.Default)
			.ObserveOn(SynchronizationContext.Current)
			.Subscribe(onNext:
				 (obj) =>
				 {
					 MainThread.BeginInvokeOnMainThread(() =>
					 {
						 UpdateBasketView();
					 });
				 });

			this.NotesTextField.ShouldBeginEditing += NotesTextFieldBeginEditing;

			this.SubmitButtonRequlator = new ClickRegulator();
			this.SubmitBreakfastRequestButton.TouchUpInside += SubmitBreakfastRequestButton_TouchUpInside;
		}

        private void SubmitBreakfastRequestButton_TouchUpInside(object sender, EventArgs e)
        {
			if (this.SubmitButtonRequlator.GetAndSet(nameof(SubmitBreakfastRequestButton_TouchUpInside)))
				return;

            try
            {
				BreakfastRequestButtonStartLoading();

				string notes = this.NotesTextField.Text;

				_ = Task.Run(async () => {
					await RequestBreakfast(notes);
				});				
			}
			catch(Exception ex)
            {
				BreakfastRequestButtonStopLoading();
				Crashes.TrackError(ex);
            }                       
        }

		private async Task RequestBreakfast(string notes)
        {
            try
            {
				//Post the Breakfast Menu request
				string appCenterInstallId = (UIApplication.SharedApplication.Delegate as AppDelegate)?.InstallationId;
				string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();
				string roomNumber = (await SecureStorage.GetAsync("RoomNumber")).ToString();
				string email = (await SecureStorage.GetAsync("Email")).ToString();
				string userIdentifier = Utils.GetUserIdentifier(roomNumber, email);

				this.BreakfastRequest = BreakfastRequestModelFactory.NewBreakfastRequest(appCenterInstallId, reservationCode, roomNumber, userIdentifier, notes, ServicesProvider.BreakfastRequestBasket.GetBasketItems());

				string breakfastRequestKey = null;
				bool refreshMenu = false;
				bool isRealTime = false;
				bool successResult = false;

				string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
				Dictionary<string, string> headers = new Dictionary<string, string>();
				headers.Add("ServerAPIToken", serverAPIToken);

				string breakfastRequestResultJsonString = await iOSUtils.PostJson(Urls.GetPostBreakfastRequestUrl(), JsonConvert.SerializeObject(this.BreakfastRequest), CancellationToken.None, headers);
				SubmitBreakfastRequestResult submitBreakfastRequestResult = (JsonConvert.DeserializeObject<SubmitBreakfastRequestResult>(breakfastRequestResultJsonString));
				breakfastRequestKey = submitBreakfastRequestResult?.Key;
				refreshMenu = submitBreakfastRequestResult?.MenuChanged ?? false;
				successResult = true;

				Tuple<bool, string> isRealTimeResult = await iOSUtils.GetJsonAsync(Urls.GetIsRealTimeServiceUrl(Enums.RoomServices.Breakfast.ToString()),CancellationToken.None, headers);
				bool requestSuccess = isRealTimeResult.Item1;
				string jsonStringResult = isRealTimeResult.Item2;

				if (requestSuccess && jsonStringResult != null)
				{
					isRealTime = bool.Parse(jsonStringResult);

					BeginInvokeOnMainThread(() => {
						HandleServiceRequestResponse(successResult, isRealTime, breakfastRequestKey, refreshMenu);
					});
				}
			}
			catch(Exception ex)
            {
				Crashes.TrackError(ex);
            }			
		}

		private void HandleServiceRequestResponse(bool isSuccess, bool isRealTime, string breakfastRequestKey, bool refreshMenu)
		{
			if (!isSuccess || string.IsNullOrEmpty(breakfastRequestKey))
			{
				BreakfastRequestButtonStopLoading();
				this.BreakfastRequestNoPartnerResponseElapsedTime = default(int);
				this.SubmitButtonRequlator?.Reset(nameof(SubmitBreakfastRequestButton_TouchUpInside));

				this.MessageSnackBar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
				{
					Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds),
					BottomMargin = UIHelpers.GetSnackBarBottomMargin()
				};
				this.MessageSnackBar.Show();
			}
			else
			{
				if (!string.IsNullOrEmpty(breakfastRequestKey))
				{
					this.BreakfastRequest.Key = breakfastRequestKey;
					this.BreakfastRequest.Status = isRealTime ? Enums.BasicServiceRequestsStatus.Received : Enums.BasicServiceRequestsStatus.Keep;

					CreateServiceRequestSubscription();

					//Subscribe to Firebase to listen for updates on the Service Request
					this.FirebaseStatusDatabaseReference?.RemoveAllObservers();

					this.FirebaseStatusDatabaseReference = ServicesProvider.FirebaseClient.Instance.GetReferenceFromUrl(Utils.GetServiceRequestUrl<BreakfastRequest>()).GetChild(this.BreakfastRequest.Key).GetChild("Status");

					this.FirebaseStatusDatabaseReference.ObserveEvent(DataEventType.Value, snapshot =>
					{
                        BreakfastRequest breakfastRequest = BreakfastRequestModelFactory.FromStatusAndKey((snapshot.GetValue()).ToString(), this.BreakfastRequest.Key);

						this.BreakfastRequest.Status = breakfastRequest.Status;

						if (BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.Received)
						{

						}
						else if (BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.SystemCanceled)
						{

						}
						else
						{
							InvokeOnMainThread(() =>
							{
								BreakfastRequestButtonStopLoading();
							});

							this.ServiceRequestSubject?.OnNext(this.BreakfastRequest);
						}
					});

				}
				else
				{
					if (refreshMenu)
					{
						BreakfastRequestButtonStopLoading();

						InitFlow();

						this.MessageSnackBar = new TTGSnackbar(iOSConstants.BreakfastSubmitReviewBasket)
						{
							Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds),
							BottomMargin = UIHelpers.GetSnackBarBottomMargin()
						};
						this.MessageSnackBar.Show();
					}
				}
			}
		}

		private void BreakfastRequestButtonStopLoading()
        {
			this.SubmitBreakfastRequestActivityIndicator.Hidden = true;
			this.SubmitBreakfastRequestActivityIndicator.StopAnimating();
		}

		private void BreakfastRequestButtonStartLoading()
		{
			this.SubmitBreakfastRequestActivityIndicator.Hidden = false;
			this.SubmitBreakfastRequestActivityIndicator.StartAnimating();
		}

		private void CreateServiceRequestSubscription()
        {
			//TODO:Move on from here!
        }

		private void UpdateBasketView()
        {
			if (ServicesProvider.BreakfastRequestBasket.GetBasketCount() == 0)
			{
				(UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);				
				return;
			}

			this.BreakfastRequestBasketTableView?.ReloadData();
		}

		public override void DisposeSubscriptions()
		{
			//Dispose all click subscriptions on all cells!
			var totalRows = this.BreakfastRequestBasketTableView.NumberOfRowsInSection(0);
			for (int i = 0; i < totalRows; i++)
			{
				try
				{
					IDisposableTableCell disposableTableCell = this.BreakfastRequestBasketTableView.CellAt(NSIndexPath.FromRowSection(i, 0)) as IDisposableTableCell;
					disposableTableCell?.DisposeSubscriptions();					
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			}

			this.BasketSubscription?.Dispose();
			this.BasketSubscription = null;

			this.MessageSnackBar?.Dismiss();
			//TODO: Comment the line below on all ViewControllers, when applied
			//this.MessageSnackBar?.Dispose();
			this.MessageSnackBar = null;

			this.GetMenuCTS?.Dispose();
			this.GetMenuCTS = null;

			this.NotesTextField.ShouldBeginEditing -= NotesTextFieldBeginEditing;
			this.SubmitBreakfastRequestButton.TouchUpInside -= SubmitBreakfastRequestButton_TouchUpInside;

			this.SubmitButtonRequlator = null;

			DisposeFirebaseSubscriptions();

			DisposeServiceRequestSubscriptions();

			base.DisposeSubscriptions();
		}

		public void DisposeServiceRequestSubscriptions()
		{
			this.ServiceRequestSubject?.Dispose();
			this.ServiceRequestSubject = null;

			this.ServiceRequestObservable = null;

			this.ServiceRequestSubscription?.Dispose();
			this.ServiceRequestSubscription = null;
		}

		public void DisposeFirebaseSubscriptions()
		{
			this.FirebaseStatusDatabaseReference?.RemoveAllObservers();
			this.FirebaseStatusDatabaseReference = null;
		}

		public override void Activated()
		{
			BindSubscriptions();
			InitFlow();
			base.Activated();
		}

		public override void DeActivated()
		{
			DisposeSubscriptions();
			CancelBreakfastServiceRequestOnBackground();
			base.DeActivated();
		}

		protected override void Dispose(bool disposing)
		{
			Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(BreakfastRequestBasketViewController));
			base.Dispose(disposing);
		}

		private void ExpirationHandler()
		{
			Analytics.TrackEvent("Canceling Meal Service Request on background expired");
		}

		private void CancelBreakfastServiceRequest()
		{
			if (this.BreakfastRequest?.Key != null && this.BreakfastRequest.Status == Enums.BasicServiceRequestsStatus.Received)
			{
				UpdateBreakfastServiceRequest(Enums.BasicServiceRequestsStatus.UserCanceled);
			}
		}

		private void UpdateBreakfastServiceRequest(Enums.BasicServiceRequestsStatus newStatus)
		{
			try
			{
				ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => {

					Task.Run(async () =>
					{
						var firebaseUserToken = token;
						var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

						var headers = new Dictionary<string, string>();
						headers.Add("ServerAPIToken", serverAPIToken);
						headers.Add("FirebaseUserToken", firebaseUserToken);

						string updateMealRequestStatusURL = Urls.GetMealRequestStatusUpdateUrl(this.BreakfastRequest.Key, ((int)newStatus).ToString(), "NaN");

						await iOSUtils.GetJson(updateMealRequestStatusURL, CancellationToken.None, headers);
					});
				}));

			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		private void CancelBreakfastServiceRequestOnBackground()
		{
			try
			{
				Task.Run(async () =>
				{
					if (this.BreakfastRequest == null)
						return;

					var iOSTaskId = UIApplication.SharedApplication.BeginBackgroundTask("CancelBreakfastServiceRequest", ExpirationHandler);

					string firebaseUserToken = string.Empty;
					ServicesProvider.FirebaseClient.User.GetIdToken(new Firebase.Auth.AuthTokenHandler((token, error) => { firebaseUserToken = token; }));

					var serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

					var headers = new Dictionary<string, string>();
					headers.Add("ServerAPIToken", serverAPIToken);
					headers.Add("FirebaseUserToken", firebaseUserToken);

					string updateBreakfastRequestStatusURL = Urls.GetBreakfastRequestStatusUpdateUrl(this.BreakfastRequest.Key, ((int)Enums.BasicServiceRequestsStatus.UserCanceled).ToString(), "NaN");

					await iOSUtils.GetJson(updateBreakfastRequestStatusURL, CancellationToken.None, headers);


					UIApplication.SharedApplication.EndBackgroundTask(iOSTaskId);
				});
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public void SetNotesText(string text)
		{
			this.NotesTextField.Text = text;
		}

		public void NotesControllerDismissed()
		{
			this.NotesViewController = null;
		}

		private bool NotesTextFieldBeginEditing(object obj)
		{
			this.NotesViewController = NotesViewController.Create();
			this.NotesViewController.SetListener(new NotesOKClickListener(this), new NotesDismissedListener(this));
			this.NotesViewController.Show(this.NotesTextField.Text);

			return false;
		}

		private class BreakfastRequestBasketTableViewSource : UITableViewSource
		{
			public BreakfastRequestBasketTableViewSource()
			{

			}

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
				var tableCell = tableView.DequeueReusableCell("BreakfastRequestBasketItemTableViewCell");

				tableCell.SelectionStyle = UITableViewCellSelectionStyle.None;

				if (tableCell is BreakfastRequestBasketItemTableViewCell breakfastRequestBasketItemTableViewCell)
				{
					breakfastRequestBasketItemTableViewCell.MakeLayout();
					breakfastRequestBasketItemTableViewCell.UpdateContent(ServicesProvider.BreakfastRequestBasket.GetBasketItems().ElementAtOrDefault(indexPath.Row));					
					breakfastRequestBasketItemTableViewCell.BindSubscriptions();
				}

				return tableCell;
			}

            public override void CellDisplayingEnded(UITableView tableView, UITableViewCell cell, NSIndexPath indexPath)
            {
				if (cell is BreakfastRequestBasketItemTableViewCell breakfastRequestBasketItemTableViewCell)
                {
					breakfastRequestBasketItemTableViewCell?.DisposeSubscriptions();
				}				
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
				return ServicesProvider.BreakfastRequestBasket.GetBasketCount();
            }

			public override nint NumberOfSections(UITableView tableView)
			{
				return 1;
			}
		}       
    }
}
