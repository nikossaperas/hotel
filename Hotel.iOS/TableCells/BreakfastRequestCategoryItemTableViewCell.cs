using System;
using System.Threading.Tasks;
using CoreGraphics;
//using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter.Crashes;
using Microsoft.Maui.ApplicationModel;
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

            string categoryFileName = Utils.GetImageFileNameFromTitle(this.BreakfastMenuCategoryItem.Title);

			if(categoryFileName == BreakfastMenuCategory.Beverages.ToString() ||
				    categoryFileName == BreakfastMenuCategory.ColdCuts.ToString() ||
					categoryFileName == BreakfastMenuCategory.Dairy.ToString() ||
					categoryFileName == BreakfastMenuCategory.Eggs.ToString() ||
					categoryFileName == BreakfastMenuCategory.Fruits.ToString() ||
					categoryFileName == BreakfastMenuCategory.Pastries.ToString() ||
                    categoryFileName == BreakfastMenuCategory.Savory.ToString() ||
                    categoryFileName == BreakfastMenuCategory.Cereals.ToString() ||
                    categoryFileName == BreakfastMenuCategory.Spreads.ToString() ||
                    categoryFileName == BreakfastMenuCategory.Sweets.ToString())
            {
                this.BreakfastRequestCategoryItemCardImageView.Image = UIImage.FromBundle(categoryFileName);
            }
            else
            {
                SetImageView(categoryFileName, categoryItem.Id);
            }
		}

        private void SetImageView(string categoryFilename,string id)
        {
            int heightPixelsSize = UIHelpers.GetPixelsFromPoints(UIHelpers.GetBreakfastCategoryImageHeight()); 

            Task.Run(async () =>
            {
                try
                {
                    //FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                    // .LoadUrl(Urls.GetBreakfastImageUrl(categoryFilename, 0, heightPixelsSize))
                    // .DownSample(0, heightPixelsSize)
                    // .Retry(Constants.ImageRetryAttempts);

                    UIImage uiImageOne = null; //await getImageTask.AsUIImageAsync();

                    if (this.BreakfastMenuCategoryItem.Id != id)
                        return;                                       

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (this.BreakfastRequestCategoryItemCardImageView == null)
                            return;

                        this.BreakfastRequestCategoryItemCardImageView.Image = uiImageOne;                        
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });             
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
