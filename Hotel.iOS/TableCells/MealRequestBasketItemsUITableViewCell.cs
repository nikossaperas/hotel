using CoreGraphics;
using Hotel.iOS.Helpers;
using System;
using System.Linq;
using System.Reactive.Linq;
using UIKit;
using Framework.Models;
using static Hotel.iOS.Helpers.NativeDisposer;
using Hotel.iOS.Services;

namespace Hotel.iOS
{
    public partial class MealRequestBasketItemsUITableViewCell : AbstractTableViewCell, ISpecialDisposable
    {
        public MealRequestBasketItemsUITableViewCell(IntPtr handle) : base(handle)
        {

        }

        public override void BindSubscriptions()
        {
            this.MealRequestBasketItemRemoveButton.TouchUpInside += MealRequestBasketItemRemoveButton_TouchUpInside;
            base.BindSubscriptions();
        }

        private void MealRequestBasketItemRemoveButton_TouchUpInside(object sender, EventArgs e)
        {
            var basketItemIndex = (sender as UIButton)?.Tag;
            var basketItem = ServicesProvider.MealRequestBasket.GetBasketItems().ElementAtOrDefault((int)basketItemIndex);
            if (basketItem != null)
            {
                ServicesProvider.MealRequestBasket.RemoveItemFromBasket(basketItem.Id);
                ServicesProvider.MealRequestBasket.BasketChanged();
            }
        }

        public void UpdateContent(MealMenuItemFlatModel mealMenuItemModel, bool viewMode = false)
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
                        TextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190, 204, 219))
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
            this.MealRequestBasketItemRemoveButton.TouchUpInside -= MealRequestBasketItemRemoveButton_TouchUpInside;
            base.DisposeSubscriptions();
        }

        public void SpecialDispose()
        {
            MealRequestBasketItemPriceUILabel?.Dispose();
            MealRequestBasketItemPriceUILabel = null;

            MealRequestBasketItemQuantityUILabel?.Dispose();
            MealRequestBasketItemQuantityUILabel = null;

            MealRequestBasketItemRemoveButton?.Dispose();
            MealRequestBasketItemRemoveButton = null;

            MealRequestBasketItemTitleUILabel?.Dispose();
            MealRequestBasketItemTitleUILabel = null;

            MealRequestBasketNotesUIStackView?.Dispose();
            MealRequestBasketNotesUIStackView = null;
        }
    }
}