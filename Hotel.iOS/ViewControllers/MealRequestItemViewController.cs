using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using FFImageLoading;
using Hotel.iOS.Helpers;
using UIKit;
using Hotel.iOS.Interfaces;
using Framework.Common;
using Framework.Models;

namespace Hotel.iOS
{
    public partial class MealRequestItemViewController : AbstractViewController
    {
        public MealMenuItemFlatModel MealMenuItemModel { get; set; }
        private IDisposable NotesClickObservable;
        private IDisposable AddToBasketObservable;
        private IDisposable RemoveQuantityObservable;
        private IDisposable AddQuantityObservable;
        private NotesViewController NotesViewController;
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

            BindSubscriptions();
        }

        private void Initialize()
        {
            this.Title = MealMenuItemModel.Title;

            this.Quantity = 1;

            ImageService.Instance.LoadUrl(UIHelpers.GetMealImageUrl(MealMenuItemModel.Image))   
                .LoadingPlaceholder("Loading", FFImageLoading.Work.ImageSource.ApplicationBundle)
                .Retry(Constants.ImageRetryAttempts)
                .DownSampleInDip(width: (int)Math.Ceiling(UIHelpers.GetStandardImageWidth()))
                .FadeAnimation(true)
                .Into(this.MenuItemUIImageView);

            this.MenuItemTitleUILabel.Text = MealMenuItemModel.Title;
            this.MenuItemDescriptionUILabel.AdjustsFontForContentSizeCategory = true;
            this.MenuItemDescriptionUILabel.Text = MealMenuItemModel.LongDescription;
            this.MenuItemSubtotalUILabel.Text = $"1 x {UIHelpers.GetDecimalStringFormatted(MealMenuItemModel.Price)} €";
            this.MenuItemTotalUILabel.Text = $"Total: {UIHelpers.GetDecimalStringFormatted(MealMenuItemModel.Price)} €";                     
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            this.RemoveQuantityObservable = this.RemoveQuantityObservable ?? Observable.FromEventPattern(
                    handler => this.RemoveQuantityUIButton.TouchUpInside += handler,
                    handler => this.RemoveQuantityUIButton.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration / 2)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext:
                    (obj) => { RemoveQuantity(); });

            this.AddQuantityObservable = this.AddQuantityObservable ?? Observable.FromEventPattern(
                    handler => this.AddQuantityUIButton.TouchUpInside += handler,
                    handler => this.AddQuantityUIButton.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration / 2)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext:
                    (obj) => { AddQuantity(); });

            this.AddToBasketObservable = this.AddToBasketObservable ?? Observable.FromEventPattern(
                   handler => this.MealMenuItemAddToBasketUIButton.TouchUpInside += handler,
                   handler => this.MealMenuItemAddToBasketUIButton.TouchUpInside -= handler)
               .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
               .SelectMany(x => x.Take(1))
               .SubscribeOn(TaskPoolScheduler.Default)
               .ObserveOn(SynchronizationContext.Current)
               .Subscribe(onNext:
                   (obj) => { AddToBasket(); DismissViewController(); });

            this.MealMenuItemNotesUITextFiled.ShouldBeginEditing += NotesTextFieldBeginEditing;        

            base.BindSubscriptions();
        }

        private bool NotesTextFieldBeginEditing(object obj)
        {
            this.NotesViewController = NotesViewController.Create();
            this.NotesViewController.SetListener(new ItemNotesOKClickListener(this),new ItemNotesDismissedListener(this));
            this.NotesViewController.Show(this.MealMenuItemNotesUITextFiled.Text);

            return false;
        }

        public override void DisposeSubscriptions()
        {
            this.RemoveQuantityObservable?.Dispose();
            this.RemoveQuantityObservable = null;

            this.AddQuantityObservable?.Dispose();
            this.AddQuantityObservable = null;

            this.AddToBasketObservable?.Dispose();
            this.AddToBasketObservable = null;

            this.NotesClickObservable?.Dispose();
            this.NotesClickObservable = null;

            this.MealMenuItemNotesUITextFiled.ShouldBeginEditing -= NotesTextFieldBeginEditing;

            base.DisposeSubscriptions();
        }

        public override void Activated()
        {
            BindSubscriptions();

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

        private class ItemNotesOKClickListener :IOnClickListener
        {
            private WeakReference<MealRequestItemViewController> WeakMealRequestItemViewController;

            public ItemNotesOKClickListener(MealRequestItemViewController mealRequestItemViewController)
            {
                this.WeakMealRequestItemViewController = new WeakReference<MealRequestItemViewController>(mealRequestItemViewController);
            }

            public void OnClick(object input)
            {
                this.WeakMealRequestItemViewController.TryGetTarget(out MealRequestItemViewController mealRequestItemViewController);
                if (mealRequestItemViewController != null && input!=null)
                {
                    mealRequestItemViewController?.SetItemNotesText(input.ToString());
                }
            }
        }

        private class ItemNotesDismissedListener:IOnDismissedListener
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
    }
}