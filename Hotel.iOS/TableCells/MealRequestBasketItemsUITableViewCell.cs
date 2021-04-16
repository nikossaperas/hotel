using CoreGraphics;
using Framework.Common;
using Hotel.iOS.Helpers;
using System;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using UIKit;
using Framework.Models;

namespace Hotel.iOS
{
    public partial class MealRequestBasketItemsUITableViewCell : AbstractTableViewCell
    {
        private IDisposable RemoveBasketItemClickObservable;
       
        public MealRequestBasketItemsUITableViewCell(IntPtr handle) : base(handle)
        {

        }

        public override void BindSubscriptions()
        {
            this.RemoveBasketItemClickObservable = this.RemoveBasketItemClickObservable ?? Observable.FromEventPattern(
                    handler => this.MealRequestBasketItemRemoveButton.TouchUpInside += handler,
                    handler => this.MealRequestBasketItemRemoveButton.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration / 2)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext:
                    (obj) =>
                    {

                        var basketItemIndex = this.MealRequestBasketItemRemoveButton.Tag;//TODO: Cast obj to UIView??
                        var basketItem = ServicesProvider.MealRequestBasket.GetBasketItems().ElementAtOrDefault((int)basketItemIndex);
                        if (basketItem != null)
                        {
                            ServicesProvider.MealRequestBasket.RemoveItemFromBasket(basketItem.Id);
                            ServicesProvider.MealRequestBasket.BasketChanged();
                        }
                    });            

            base.BindSubscriptions();
        }

        public void UpdateContent(MealMenuItemFlatModel mealMenuItemModel,bool viewMode = false)
        {
            this.MealRequestBasketItemQuantityUILabel.Text = $"{mealMenuItemModel.Quantity} x";
            this.MealRequestBasketItemPriceUILabel.Text = $"{mealMenuItemModel.Price} €";
            this.MealRequestBasketItemTitleUILabel.Text = mealMenuItemModel.Title;

            if (viewMode)
                this.MealRequestBasketItemRemoveButton.Hidden = true;

            MealRequestBasketNotesUIStackView.ArrangedSubviews.ToList().ForEach(v => v.RemoveFromSuperview());

            if (!string.IsNullOrEmpty(mealMenuItemModel.Notes))
            {
                var allLabelsTexts = mealMenuItemModel.Notes.Split('#', StringSplitOptions.RemoveEmptyEntries).ToList();

                var NotesStackViewHeight = 0.0f;
                foreach (var labelText in allLabelsTexts)
                {  
                    var label = new UILabel
                    {
                        Frame = new CGRect(0, 0, MealRequestBasketNotesUIStackView.Frame.Width, (float)UIHelpers.GetHeightForLabel() - UIHelpers.GetStandardPadding()),
                        Text = labelText,
                        Lines = 1,                        
                        TextAlignment = UITextAlignment.Left,
                        LineBreakMode = UILineBreakMode.TailTruncation,
                        Font = UIFont.SystemFontOfSize(17),
                        AutosizesSubviews = true,
                        ClearsContextBeforeDrawing = true,                                         
                        TextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190,204,219))
                    };

                    label.SizeToFit();

                    NotesStackViewHeight += (float)UIHelpers.GetHeightForLabel();
                    
                    MealRequestBasketNotesUIStackView.AddArrangedSubview(label);                    
                }

                MealRequestBasketNotesUIStackView.Spacing = 0;
                var stackViewFrame = MealRequestBasketNotesUIStackView.Frame;
                stackViewFrame.Height = NotesStackViewHeight;

                MealRequestBasketNotesUIStackView.LayoutIfNeeded();                
            }
            else
            {
                MealRequestBasketNotesUIStackView.Spacing = 0;
                var stackViewFrame = MealRequestBasketNotesUIStackView.Frame;
                stackViewFrame.Height = 0;
            }

            this.MealRequestBasketItemRemoveButton.Tag = ServicesProvider.MealRequestBasket.GetBasketItems().IndexOf(mealMenuItemModel);
        }

        public override void DisposeSubscriptions()
        {
            this.RemoveBasketItemClickObservable?.Dispose();
            this.RemoveBasketItemClickObservable = null;

            base.DisposeSubscriptions();
        }
    }
}