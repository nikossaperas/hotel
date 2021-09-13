using System;
using CoreGraphics;
using Framework.Helpers;
using Framework.Models;
using UIKit;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
    public partial class BreakfastRequestCategoryItemTableViewCell : AbstractTableViewCell, ISpecialDisposable
    {
        private bool CardViewMade { get; set; }
        private BreakfastMenuItemFlatModel BreakfastMenuCategoryItem;

        public BreakfastRequestCategoryItemTableViewCell(IntPtr handle) : base(handle)
        {

        }

        public void UpdateContent(BreakfastMenuItemFlatModel categoryItem)
        {
            this.BreakfastMenuCategoryItem = categoryItem;

            this.BreakfastRequestCategoryItemCardLabel.Text = $" {this.BreakfastMenuCategoryItem.Title}  ";

            BreakfastRequestCategoryItemCardImageView.Image = UIImage.FromBundle(Utils.GetImageFileNameFromTitle(this.BreakfastMenuCategoryItem.Title));
        }

        public void MakeCardView()
        {
            if (this.CardViewMade)
                return;

            this.BreakfastRequestCategoryItemCardLabel.Layer.CornerRadius = 4.0f;
            this.BreakfastRequestCategoryItemCardLabel.Layer.MasksToBounds = true;

            BreakfastRequestCategoryItemCardView.Layer.CornerRadius = 4.0f;
            BreakfastRequestCategoryItemCardView.Layer.ShadowColor = UIColor.Gray.CGColor;
            BreakfastRequestCategoryItemCardView.Layer.ShadowOffset = new CGSize(width: 0.0, height: 0.0);
            BreakfastRequestCategoryItemCardView.Layer.ShadowRadius = 12.0f;
            BreakfastRequestCategoryItemCardView.Layer.ShadowOpacity = 0.7f;

            BreakfastRequestCategoryItemCardWrapper.Layer.CornerRadius = 4.0f;
            BreakfastRequestCategoryItemCardWrapper.Layer.MasksToBounds = true;

            this.BreakfastRequestCategoryItemCardImageView.ContentMode = UIViewContentMode.ScaleAspectFill;

            this.CardViewMade = true;
        }

        public override void DisposeSubscriptions()
        {
            this.BreakfastMenuCategoryItem = null;
        }

        public void SpecialDispose()
        {
            BreakfastRequestCategoryItemCardView?.Dispose();
            BreakfastRequestCategoryItemCardView = null;

            BreakfastRequestCategoryItemCardWrapper?.Dispose();
            BreakfastRequestCategoryItemCardWrapper = null;

            BreakfastRequestCategoryItemCardImageView?.Dispose();
            BreakfastRequestCategoryItemCardImageView = null;

            BreakfastRequestCategoryItemCardLabel?.Dispose();
            BreakfastRequestCategoryItemCardLabel = null;
        }
    }
}
