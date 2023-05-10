using System;
//using FFImageLoading;
using Hotel.iOS.Helpers;
using UIKit;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Models;
using Microsoft.AppCenter.Analytics;
using Framework.Helpers;
using Hotel.iOS.Services;
using System.Threading.Tasks;
using System.Collections.Generic;
using Framework.Interfaces;
using TTGSnackBar;

namespace Hotel.iOS
{
    public partial class MealRequestItemViewController : AbstractViewController, IFirebaseRequestEventListener
    {
        public MealMenuItemFlatModel MealMenuItemModel { get; set; }
        private NotesViewController NotesViewController;
        private ClickRegulator AddToBasketButtonRequlator { get; set; }
        private ServiceRequestLimitsChecker ServiceRequestLimitsChecker { get; set; }
        private int Quantity;

        public MealRequestItemViewController(IntPtr handle) : base(handle)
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

            this.MealMenuItemAddToBasketUIButton.Enabled = this.MealMenuItemModel.IsAvailable;
            this.RemoveQuantityUIButton.Enabled = this.MealMenuItemModel.IsAvailable;
            this.AddQuantityUIButton.Enabled = this.MealMenuItemModel.IsAvailable;

            this.MealMenuItemAddToBasketUIButton.BackgroundColor = !this.MealMenuItemModel.IsAvailable
                ? new UIColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f))
                : new UIColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f));

            this.MealMenuItemNotesUITextFiled.Layer.BorderColor = UIHelpers.GetPrimaryLightColor();
            this.MealMenuItemNotesUITextFiled.Layer.CornerRadius = 4;
            this.MealMenuItemNotesUITextFiled.Layer.BorderWidth = 2f;

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            this.AddToOrderActivityIndicator.Hidden = true;
            this.AddToOrderActivityIndicator.StopAnimating();

            if (ServicesProvider.MealRequestBasket.IsMealRequestCompleted)
            {
                (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
                return;
            }
        }

        private void Initialize()
        {
            this.Title = MealMenuItemModel.Title;

            this.Quantity = 1;

            //ImageService.Instance.LoadUrl(UIHelpers.GetMealImageUrl(MealMenuItemModel.Image))
            //	.LoadingPlaceholder("Loading", FFImageLoading.Work.ImageSource.ApplicationBundle)
            //	.Retry(Constants.ImageRetryAttempts)
            //	.DownSampleInDip(width: (int)Math.Ceiling(UIHelpers.GetStandardImageWidth()))
            //	.FadeAnimation(true)
            //	.Into(this.MenuItemUIImageView);

            ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(UIHelpers.GetMealImageUrl(MealMenuItemModel.Image)), (image, somestring) =>
            {
                this.MenuItemUIImageView.Image = image;
            });

            this.MenuItemTitleUILabel.Text = MealMenuItemModel.Title;
            this.MenuItemDescriptionUILabel.AdjustsFontForContentSizeCategory = true;
            this.MenuItemDescriptionUILabel.Text = MealMenuItemModel.LongDescription;
            this.MenuItemSubtotalUILabel.Text = $"1 x {UIHelpers.GetDecimalStringFormatted(MealMenuItemModel.Price)} €";
            this.MenuItemTotalUILabel.Text = $"Total: {UIHelpers.GetDecimalStringFormatted(MealMenuItemModel.Price)} €";
        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);
            DisposeSubscriptions();

            if (this.IsMovingFromParentViewController)
                this.View.DisposeEx();
        }

        public override void BindSubscriptions()
        {
            this.AddToBasketButtonRequlator = new ClickRegulator();
            this.ServiceRequestLimitsChecker = new ServiceRequestLimitsChecker();

            this.RemoveQuantityUIButton.TouchUpInside += RemoveQuantityUIButton_TouchUpInside;
            this.AddQuantityUIButton.TouchUpInside += AddQuantityUIButton_TouchUpInside;
            this.MealMenuItemAddToBasketUIButton.TouchUpInside += MealMenuItemAddToBasketUIButton_TouchUpInside;
            this.MealMenuItemNotesUITextFiled.ShouldBeginEditing += NotesTextFieldBeginEditing;

            base.BindSubscriptions();
        }

        private void RemoveQuantityUIButton_TouchUpInside(object sender, EventArgs e)
        {
            RemoveQuantity();
        }

        private void AddQuantityUIButton_TouchUpInside(object sender, EventArgs e)
        {
            AddQuantity();
        }

        private async void MealMenuItemAddToBasketUIButton_TouchUpInside(object sender, EventArgs e)
        {
            if (this.AddToBasketButtonRequlator.GetAndSet(nameof(MealMenuItemAddToBasketUIButton_TouchUpInside)))
                return;

            if (!await ServicesProvider.Account.ValidCheckedInReservation())
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.PleaseVerifyYourReservationFirst);
                this.AddToBasketButtonRequlator.Reset(nameof(MealMenuItemAddToBasketUIButton_TouchUpInside));
                return;
            }
            else if (await ServicesProvider.Account.IsCurrentDateOutsizeReservationDates())
            {
                ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.ExpiredReservation);
                this.AddToBasketButtonRequlator.Reset(nameof(MealMenuItemAddToBasketUIButton_TouchUpInside));
                return;
            }
            else
            {
                if (ServicesProvider.FirebaseClient.User == null)
                {
                    await Task.Run(async () => { await ServicesProvider.FirebaseClient.Authorize(); });

                    if (!UIHelpers.IsViewControllerVisible(this))
                        return;

                    if (ServicesProvider.FirebaseClient.User == null)
                    {
                        ServicesProvider.AlertProvider.ShowAndAutoDismiss(iOSConstants.GeneralErrorMessage);
                        this.AddToBasketButtonRequlator.Reset(nameof(MealMenuItemAddToBasketUIButton_TouchUpInside));
                        return;
                    }
                }

                bool shouldLimitServiceRequests = await ServiceRequestLimitsChecker?.ShouldLimitServiceRequests(Enums.RoomServices.Meal.ToString());
                if (!shouldLimitServiceRequests)
                {
                    AddToBasket();
                    DismissViewController();
                }
                else
                {
                    this.AddToOrderActivityIndicator.Hidden = false;
                    this.AddToOrderActivityIndicator.StartAnimating();

                    this.ServiceRequestLimitsChecker.CountRequestedServices(this);
                }
            }
        }

        private bool NotesTextFieldBeginEditing(object obj)
        {
            this.NotesViewController = NotesViewController.Create();
            this.NotesViewController.SetListener(new ItemNotesOKClickListener(this), new ItemNotesDismissedListener(this));
            this.NotesViewController.Show(this.MealMenuItemNotesUITextFiled.Text);

            return false;
        }

        public override void DisposeSubscriptions()
        {
            this.AddQuantityUIButton.TouchUpInside -= AddQuantityUIButton_TouchUpInside;
            this.MealMenuItemAddToBasketUIButton.TouchUpInside -= MealMenuItemAddToBasketUIButton_TouchUpInside;
            this.MealMenuItemNotesUITextFiled.ShouldBeginEditing -= NotesTextFieldBeginEditing;
            this.RemoveQuantityUIButton.TouchUpInside -= RemoveQuantityUIButton_TouchUpInside;

            this.AddToBasketButtonRequlator?.Dispose();
            this.AddToBasketButtonRequlator = null;

            this.ServiceRequestLimitsChecker?.Dispose();
            this.ServiceRequestLimitsChecker = null;

            if (this.NotesViewController != null)
                this.NotesViewController.DismissViewController(false, null);

            this.NotesViewController = null;

            base.DisposeSubscriptions();
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitFlow();

            this.NotesViewController?.Activated();

            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();

            this.NotesViewController?.DeActivated();

            base.DeActivated();
        }

        private void RemoveQuantity()
        {
            this.Quantity--;

            if (this.Quantity <= 1)
            {
                DismissViewController();
            }
            else
            {
                this.MealMenuItemModel.Quantity = this.Quantity;
                EvaluateTotals();
            }
        }

        private void AddQuantity()
        {
            if (this.Quantity >= 20)
                return;

            this.Quantity++;
            this.MealMenuItemModel.Quantity = this.Quantity;
            EvaluateTotals();
        }

        private void AddToBasket()
        {
            var notes = this.MealMenuItemNotesUITextFiled.Text.Replace("#", "");

            this.MealMenuItemModel.Notes = string.IsNullOrEmpty(notes) ? string.Empty : $"{this.Quantity}-{notes}";
            this.MealMenuItemModel.Quantity = this.Quantity;
            ServicesProvider.MealRequestBasket.AddItemToBasket(this.MealMenuItemModel.GetCopy());
        }

        private void EvaluateTotals()
        {
            this.MenuItemSubtotalUILabel.Text = $"{this.Quantity} x {UIHelpers.GetDecimalStringFormatted(this.MealMenuItemModel.Price)} €";
            this.MenuItemTotalUILabel.Text = $"Total: {UIHelpers.GetDecimalStringFormatted((this.Quantity * decimal.Parse(this.MealMenuItemModel.Price)).ToString())} €";
        }

        private void DismissViewController()
        {
            (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);
        }

        private void SetItemNotesText(string text)
        {
            this.MealMenuItemNotesUITextFiled.Text = text;
        }

        private void ItemNotesControllerDismissed()
        {
            this.NotesViewController = null;
        }

        private class ItemNotesOKClickListener : IOnClickListener
        {
            private WeakReference<MealRequestItemViewController> WeakMealRequestItemViewController;

            public ItemNotesOKClickListener(MealRequestItemViewController mealRequestItemViewController)
            {
                this.WeakMealRequestItemViewController = new WeakReference<MealRequestItemViewController>(mealRequestItemViewController);
            }

            public void OnClick(object input)
            {
                this.WeakMealRequestItemViewController.TryGetTarget(out MealRequestItemViewController mealRequestItemViewController);
                if (mealRequestItemViewController != null && input != null)
                {
                    mealRequestItemViewController?.SetItemNotesText(input.ToString());
                }
            }
        }

        private class ItemNotesDismissedListener : IOnDismissedListener
        {
            private WeakReference<MealRequestItemViewController> WeakMealRequestItemViewController;

            public ItemNotesDismissedListener(MealRequestItemViewController mealRequestItemViewController)
            {
                this.WeakMealRequestItemViewController = new WeakReference<MealRequestItemViewController>(mealRequestItemViewController);
            }

            public void OnDismissed()
            {
                this.WeakMealRequestItemViewController.TryGetTarget(out MealRequestItemViewController mealRequestItemViewController);
                if (mealRequestItemViewController != null)
                {
                    mealRequestItemViewController?.ItemNotesControllerDismissed();
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            //Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(MealRequestItemViewController));
            base.Dispose(disposing);
        }

        public void HandleRequestedServices(Type type, List<IRequestModel> serviceModels)
        {
            if (!UIHelpers.IsViewControllerVisible(this))
                return;

            this.AddToOrderActivityIndicator.Hidden = true;
            this.AddToOrderActivityIndicator.StopAnimating();

            if (!this.ServiceRequestLimitsChecker.IsServiceRequestLimitReached(serviceModels))
            {
                AddToBasket();
                DismissViewController();
            }
            else
            {
                TTGSnackbar messageSnackbar = new TTGSnackbar(iOSConstants.ServiceRequestLimitReached)
                {
                    Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSecondsShort),
                    BottomMargin = UIHelpers.GetSnackBarBottomMargin()
                };
                messageSnackbar.Show();

                this.AddToBasketButtonRequlator.Reset(nameof(MealMenuItemAddToBasketUIButton_TouchUpInside));
            }
        }
    }
}