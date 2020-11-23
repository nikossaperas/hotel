using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Foundation;
using IlianthosHouses.Helpers;
using IlianthosHouses.Models;
using Microsoft.AppCenter.Crashes;
using UIKit;

namespace IlianthosHouses
{
    public partial class InformationItemsViewController : AbstractViewController
    {
        public Enums.InfoOptions Option { get; set; }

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
	        Task.Factory.StartNew(async () =>
	        {
		        this.GetInformationItemsCTS = new CancellationTokenSource();
		        var jsonResult = await Utils.GetJson(UIHelpers.GetInformationItemsUrl(this.Option.ToString()), this.GetInformationItemsCTS.Token, null);

		        try
		        {
			        var infoItems = Newtonsoft.Json.JsonConvert.DeserializeObject<List<InfoItem>>(jsonResult);
			        if (infoItems.Any())
			        {
				        InvokeOnMainThread(() =>
				        {
					        HandleModel(infoItems);
				        });
			        }
		        }
		        catch (Exception ex)
		        {
			        Crashes.TrackError(ex);

			        InvokeOnMainThread(() =>
			        {
				        ServicesProvider.AlertProvider.Show(Constants.GeneralErrorMessage);
			        });
		        }
	        });
        }

        public void HandleModel(List<InfoItem> infoItems)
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
	        private List<InfoItem> InfoItems { get; set; }

			public InfoItemsTableViewSource(List<InfoItem> infoItems)
			{
				this.InfoItems = infoItems;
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