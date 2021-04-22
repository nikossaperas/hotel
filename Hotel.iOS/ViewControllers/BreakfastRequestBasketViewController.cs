using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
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

namespace Hotel.iOS
{
	public partial class BreakfastRequestBasketViewController : AbstractViewController,INotesViewCotroller
	{
		private CancellationTokenSource GetMenuCTS { get; set; }
		private TTGSnackbar MessageSnackBar { get; set; }
		private IDisposable BasketSubscription { get; set; }
		private NotesViewController NotesViewController { get; set; }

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
					Duration = TimeSpan.FromSeconds(4),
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
					disposableTableCell?.DisposeCell();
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

			this.View.DisposeEx();

			base.DisposeSubscriptions();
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

		private void CancelBreakfastServiceRequestOnBackground()
        {
			//TODO!!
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
