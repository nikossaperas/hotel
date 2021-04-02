using System;
using System.Linq;
using Foundation;
using Hotel.iOS.Helpers;
using Framework.Models;
using UIKit;
using System.Collections.Generic;
using Hotel.iOS.Interfaces;
using Microsoft.AppCenter.Crashes;

namespace Hotel.iOS
{
	public partial class BreakfastRequestCategoryItemsViewController : AbstractViewController
	{
        public string CategoryId { get; set; }

        public BreakfastRequestCategoryItemsViewController (IntPtr handle) : base (handle)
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

            BreakfastMenuItemFlatModel category = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == this.CategoryId && i.IsCategory);
            if (category == null)
                return;

            this.Title = category.Title;
            this.NavigationController.NavigationBar.Hidden = false;

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            BreakfastMenuItemFlatModel category = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == this.CategoryId && i.IsCategory);
            if (category == null)
                return;

            this.BreakfastRequestCategoryItemsUITableView.Source = new BreakfastCategoryItemsTableViewSource(ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().Where(i=>i.CategoryId == category.Id).Select(i=>i.GetCopy()).ToList());
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            //Dispose all click subscriptions on all cells!
            var totalRows = this.BreakfastRequestCategoryItemsUITableView.NumberOfRowsInSection(0);
            for(int i = 0; i < totalRows; i++)
            {
                try
                {                    
                    IDisposableTableCell disposableTableCell = this.BreakfastRequestCategoryItemsUITableView.CellAt(NSIndexPath.FromRowSection(i,0)) as IDisposableTableCell;
                    disposableTableCell?.DisposeSubscriptions();
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            }            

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
            base.DeActivated();
        }

        public void CategoryItemClicked(string itemId)
        {
            //Show the botom shit dialog fragment
            ShowBottomSheetDialogView();
        }

        private void ShowBottomSheetDialogView()
        {
            UIView.Animate(0.3, () => {

                BreakfastRequestBottomSheetDialogViewHeightConstraint.Constant = 400;
                this.View.LayoutIfNeeded();
            });
        }

        private void HideBottomSheetDialogView()
        {
            UIView.Animate(0.3, () => {

                BreakfastRequestBottomSheetDialogViewHeightConstraint.Constant = 0;
                this.View.LayoutIfNeeded();
            });
        }

        private class BreakfastCategoryItemsTableViewSource : UITableViewSource
        {
            private List<BreakfastMenuItemFlatModel> BreakfastCategoryItemsModels { get; set; }

            public BreakfastCategoryItemsTableViewSource(List<BreakfastMenuItemFlatModel> categoryItems)
            {
                this.BreakfastCategoryItemsModels = categoryItems;
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {
                var tableCell = tableView.DequeueReusableCell("BreakfastRequestCategoryItemsTableViewCell");

                int itemOneIndex = indexPath.Row * 2;
                int itemTwoIndex = itemOneIndex + 1;

                BreakfastMenuItemFlatModel modelOneItem = itemOneIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemOneIndex] : null;
                BreakfastMenuItemFlatModel modelTwoItem = itemOneIndex <= this.BreakfastCategoryItemsModels.Count - 1 ? this.BreakfastCategoryItemsModels[itemTwoIndex] : null;

                if (tableCell is BreakfastRequestCategoryItemsTableViewCell breakfastRequestCategoryItemsTableViewCell)
                {
                    breakfastRequestCategoryItemsTableViewCell.MakeLayout();
                    breakfastRequestCategoryItemsTableViewCell.UpdateContent(modelOneItem,modelTwoItem);
                    breakfastRequestCategoryItemsTableViewCell.SetClickListener(new CategoryItemClickListener());
                    breakfastRequestCategoryItemsTableViewCell.BindSubscriptions();
                }

                return tableCell;
            }

            public override nint NumberOfSections(UITableView tableView)
            {
                return 1;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {
                return (int)Math.Ceiling((decimal)this.BreakfastCategoryItemsModels.Count / 2);
            }
        }

        private class CategoryItemClickListener : IOnClickListener
        {
            public void OnClick(object input = null)
            {
                //Get current View controller
                var currentViewController = UIHelpers.GetCurrentViewController();
                if(currentViewController is BreakfastRequestCategoryItemsViewController breakfastRequestCategoryItemsViewController)
                {
                    breakfastRequestCategoryItemsViewController.CategoryItemClicked(input?.ToString());                    
                }                
            }
        }
    }
}
