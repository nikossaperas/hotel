using System;
using System.Collections.Generic;
using System.Linq;
using Firebase.Database;
using Foundation;
using Framework.Models;
using Hotel.iOS.Helpers;
using UIKit;

namespace Hotel.iOS
{
	public partial class BreakfastRequestViewController : AbstractViewController
	{
        private DatabaseReference FirebaseBreakfastMenuVersionReference;
        private nuint? FirebaseBreakfastMenuVersionReferenceObserver;

        public BreakfastRequestViewController (IntPtr handle) : base (handle)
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
            //if (this.NavigationController.NavigationBar.TopItem != null)
            //{
            //    this.NavigationController.NavigationBar.TopItem.Title = "Back";
            //}

            BindSubscriptions();
            InitBreakfastRequestFlow();
        }

        private void InitBreakfastRequestFlow()
        {
            //Check the Breakfast Basket if there is a menu withinit
            //if yes create a source from this menu
            List<BreakfastMenuItemFlatModel> basketBreakfastMenu = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu();
            
            if (basketBreakfastMenu != null)
            {
                List<BreakfastMenuItemFlatModel> breakfastCategories = basketBreakfastMenu.Where(item => item.IsCategory).Select(item => item.GetCopy()).ToList();

                this.BreakfastRequestActivityIndicator.Hidden = true;
                this.BreakfastRequestActivityIndicator.StopAnimating();
                this.BreakfastRequestMessageLabel.Text = string.Empty;
                this.BreakfastRequestMessageLabel.Hidden = true;

                this.BreakfastCategoriesUITableView.Source = new BreakfastCategoriesTableViewSource(this, breakfastCategories, ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion());

            }
            else if (basketBreakfastMenu == null || this.BreakfastCategoriesUITableView.Source == null)
            {
                this.BreakfastCategoriesUITableView.Source = new BreakfastCategoriesTableViewSource(this,new List<BreakfastMenuItemFlatModel>(),"InitNoVersion");

                this.BreakfastRequestActivityIndicator.Hidden = false;
                this.BreakfastRequestActivityIndicator.StartAnimating();
                this.BreakfastRequestMessageLabel.Text = iOSConstants.BreakfastRequestGettingMenu;
                this.BreakfastRequestMessageLabel.Hidden = false;
            }

            //TODO:Show/Hide the Basket button

            CreateBreakfastMenuVersionSubscriptions();
        }

        private void CreateBreakfastMenuVersionSubscriptions()
        {
            //TODO: Move on from here as in MealRequestViewController(for the Firebase Listener)
            //And the logic from the BreakfastRequestActivity
        }

        public void HandleCategorySelected(int categoryIndex)
        {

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
            base.DisposeSubscriptions();
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitBreakfastRequestFlow();

            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        private class BreakfastCategoriesTableViewSource : UITableViewSource
        {
            private WeakReference<BreakfastRequestViewController> WeakBreakfastRequestViewController;
            private string MenuVersion;
            private List<BreakfastMenuItemFlatModel> MenuCategories;

            public BreakfastCategoriesTableViewSource(BreakfastRequestViewController breakfastRequestViewController, List<BreakfastMenuItemFlatModel> menuCtegories, string menuVersion)
            {
                this.WeakBreakfastRequestViewController = new WeakReference<BreakfastRequestViewController>(breakfastRequestViewController);
                this.MenuVersion = menuVersion;
                this.MenuCategories = menuCtegories;
            }

            public override UITableViewCell GetCell(UITableView tableView, NSIndexPath indexPath)
            {               
                var tableCell = tableView.DequeueReusableCell("BreakfastRequestCategoryItemTableViewCell");
                var categoryItem = this.MenuCategories?.ElementAtOrDefault(indexPath.Row);
                if (tableCell is BreakfastRequestCategoryItemTableViewCell breakfastRequestCategoryItemTableViewCell && categoryItem != null)
                {
                    breakfastRequestCategoryItemTableViewCell.UpdateContent(categoryItem);
                }

                tableCell.Tag = indexPath.Row;
                return tableCell;
            }

            public override nint RowsInSection(UITableView tableview, nint section)
            {                
                return this.MenuCategories?.Count ?? 0;
            }

            public override void RowSelected(UITableView tableView, NSIndexPath indexPath)
            {
                this.WeakBreakfastRequestViewController.TryGetTarget(out BreakfastRequestViewController breakfastRequestViewController);
                breakfastRequestViewController?.HandleCategorySelected(indexPath.Row);

                tableView.DeselectRow(indexPath, false);
            }
        }
    }
}
