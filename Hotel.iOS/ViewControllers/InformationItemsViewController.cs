using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter.Crashes;
using UIKit;
using Framework.Models;
using Framework.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Services;

namespace Hotel.iOS
{
    public partial class InformationItemsViewController : AbstractViewController
    {
        public iOSEnums.InfoOptions Option { get; set; }

        private CancellationTokenSource GetInformationItemsCTS { get; set; }

        public InformationItemsViewController (IntPtr handle) : base (handle)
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
			this.Title = Option.ToString();

	        BindSubscriptions();
	        InitializeInformationItemsFlow();
        }		

		public override void ViewDidDisappear(bool animated)
        {
	        base.ViewDidDisappear(animated);
	        DisposeSubscriptions();
        }

        private void Initialize()
        {

        }

        private void InitializeInformationItemsFlow()
        {
	        Task.Run(async () =>
	        {
				InvokeOnMainThread(() =>
				{
					InformationItemsUIActivityIndicator.Hidden = false;
					InformationItemsUIActivityIndicator.StartAnimating();
				});

				this.GetInformationItemsCTS = new CancellationTokenSource();
		        var jsonResult = await iOSUtils.GetJson(Urls.GetInfosUrl(this.Option.ToString()), this.GetInformationItemsCTS.Token, null);

		        try
		        {
					var infoItems = Newtonsoft.Json.JsonConvert.DeserializeObject<List<InformationItem>>(jsonResult);
			        if (infoItems.Any())
			        {
				        InvokeOnMainThread(() =>
				        {
					        HandleModel(infoItems);
							InformationItemsUIActivityIndicator.Hidden = true;
							InformationItemsUIActivityIndicator.StopAnimating();
						});
			        }
                    else
                    {
						InvokeOnMainThread(() =>
						{
							InformationItemsUIActivityIndicator.Hidden = true;
							InformationItemsUIActivityIndicator.StopAnimating();
						});
					}
		        }
		        catch (Exception ex)
		        {
			        Crashes.TrackError(ex);

			        InvokeOnMainThread(() =>
			        {
						InformationItemsUIActivityIndicator.Hidden = true;
						InformationItemsUIActivityIndicator.StopAnimating();
						ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
			        });
		        }
	        });
        }

        public void HandleModel(List<InformationItem> infoItems)
        {			
			this.InfoItemUITableView.Source = new InfoItemsTableViewSource(infoItems);
			this.InfoItemUITableView.ReloadData();
		}

        public override void BindSubscriptions()
        {
	        base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
	        GetInformationItemsCTS?.Cancel();
		    GetInformationItemsCTS?.Dispose();
	        GetInformationItemsCTS = null;
            base.DisposeSubscriptions();
        }

        public override void Activated()
        {
	        BindSubscriptions();
	        base.Activated();
        }

        public override void DeActivated()
        {
	        DisposeSubscriptions();
	        base.DeActivated();
        }		

		private class InfoItemsTableViewSource : UITableViewSource
        {
	        private List<InformationItem> InfoItems { get; set; }

			public InfoItemsTableViewSource(List<InformationItem> infoItems)
			{
				this.InfoItems = infoItems;
			}

			public override void WillDisplay(UITableView tableView, UITableViewCell cell, NSIndexPath indexPath)
			{
				if (cell is IDisposableTableCell bindableCell)
				{
					bindableCell.BindSubscriptions();
				}
			}

			public override void CellDisplayingEnded(UITableView tableView, UITableViewCell cell, NSIndexPath indexPath)
			{
				if (cell is IDisposableTableCell bindableCell)
				{
					bindableCell.DisposeSubscriptions();
				}
			}

			public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
	        {
		        var tableCell = tableView.DequeueReusableCell("InfoItemUITableViewCell");
		        var infoItem = InfoItems?.ElementAtOrDefault(indexPath.Row);
                				
				if (tableCell is InfoItemUITableViewCell infoItemUITableViewCell && infoItem != null)
				{

					infoItemUITableViewCell.MakeCardView();
				   infoItemUITableViewCell.UpdateContent(infoItem);
				}

				tableCell.Tag = indexPath.Row;
		        return tableCell;
	        }

	        public override nint RowsInSection(UITableView tableview, nint section)
	        {
		        return InfoItems?.Count ?? 0;
	        }

	        public override void RowSelected(UITableView tableView, NSIndexPath indexPath)
	        {
		        
	        }
        }
    }
}