using CoreGraphics;
using IlianthosHouses.Helpers;
using IlianthosHouses.Models;
using System;
using UIKit;

namespace IlianthosHouses
{
    public partial class SleepingArrangementsTableViewCell : AbstractTableViewCell
    {
        public SleepingArrangementsTableViewCell (IntPtr handle) : base (handle)
        {
            
        }

        public override void LayoutSubviews()
        {
            base.LayoutSubviews();
            this.ContentView.Bounds = ContentView.Frame.Inset(UIHelpers.GetTableCellsMargin(), UIHelpers.GetTableCellsMargin());
            this.ContentView.Layer.BorderColor = UIColor.White.CGColor;
            this.ContentView.Layer.BorderWidth = UIHelpers.GetBorderWidth();
            this.ContentView.Layer.CornerRadius = UIHelpers.GetCornerRadius();
        }

        public void BindData(FlatAmenity amenity)
        {
	        this.SleepingArrangementsText.Text = amenity.Text;
	        this.SleepingArrangementsTitle.Text = amenity.Title;
            this.SleepingArrangementsText.SizeToFit();
            this.SleepingArrangementsTitle.SizeToFit();
            //Set the first image
            if (amenity.Text.Contains("double"))
			{
				this.SleepingArrangementsUIImageViewOne.Image = UIImage.FromBundle("DoubleBed");
            }
			if (amenity.Text.Contains("sofa") || amenity.Text.Contains("single"))
			{
				this.SleepingArrangementsUIImageViewOne.Image = UIImage.FromBundle("SingleBed");
			}
			
			//Set the second image
			if (amenity.Text.Contains("mattress"))
			{
				this.SleepingArrangementsUIImageViewTwo.Hidden = false;
				this.SleepingArrangementsUIImageViewTwo.Image = UIImage.FromBundle("Mattress");
			}
			else
			{
				this.SleepingArrangementsUIImageViewTwo.Hidden = true;
			}
		}

        public override void BindSubscriptions()
        {
            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            base.DisposeSubscriptions();
        }
    }
}