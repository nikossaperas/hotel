using System;
using System.Threading.Tasks;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Microsoft.AppCenter.Crashes;
using UIKit;
using Xamarin.Essentials;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
	public partial class HotelShopProductsTableViewCell : AbstractTableViewCell, ISpecialDisposable
	{
        private string FirstItemId { get; set; }
        private string SecondItemId { get; set; }

        public HotelShopProductsTableViewCell (IntPtr handle) : base (handle)
		{

		}

        public void MakeLayout()
        {
            this.HotelShopProductOneTitleLabel.Font = UIFont.FromName("Laila SemiBold", 17);
            this.HotelShopProductOnePriceLabel.Font = UIFont.FromName("Laila SemiBold", 17);

            this.HotelShopProductTwoTitleLabel.Font = UIFont.FromName("Laila SemiBold", 17);
            this.HotelShopProductTwoPriceLabel.Font = UIFont.FromName("Laila SemiBold", 17);
        }

        public void UpdateContent(HotelShopProduct firstProduct,HotelShopProduct secondProduct)
        {
            if(firstProduct != null)
            {
                this.FirstItemId = firstProduct.Id;
                this.HotelShopProductOneTitleLabel.Text = firstProduct.Title;
                this.HotelShopProductOneTitleLabel.TextColor = firstProduct.IsAvailable ? UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f)) : UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));

                this.HotelShopProductOnePriceLabel.Text = $"{firstProduct.Price} €";
                this.HotelShopProductOnePriceLabel.TextColor = firstProduct.IsAvailable ? UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f)) : UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));

                SetImageOne(firstProduct.Image, firstProduct.Id, firstProduct.IsAvailable);
            }
            else
            {
                this.FirstItemId = null;
                this.HotelShopProductOneTitleLabel.Text = string.Empty;
                this.HotelShopProductOnePriceLabel.Text = string.Empty;
                this.HotelShopProductOneImageView.Image = null;
            }

            if (secondProduct != null)
            {
                this.SecondItemId = secondProduct.Id;
                this.HotelShopProductTwoTitleLabel.Text = secondProduct.Title;
                this.HotelShopProductTwoTitleLabel.TextColor = secondProduct.IsAvailable ? UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f)) : UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));

                this.HotelShopProductTwoPriceLabel.Text = $"{secondProduct.Price} €";
                this.HotelShopProductTwoPriceLabel.TextColor = secondProduct.IsAvailable ? UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f)) : UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(190f, 204f, 219f));

                SetImageTwo(secondProduct.Image, secondProduct.Id, secondProduct.IsAvailable);
            }
            else
            {
                this.SecondItemId = null;
                this.HotelShopProductTwoTitleLabel.Text = string.Empty;
                this.HotelShopProductTwoPriceLabel.Text = string.Empty;
                this.HotelShopProductTwoImageView.Image = null;
            }
        }

        private void SetImageOne(string imageName, string id, bool isAvailable)
        {
            int heightPixelsSize = UIHelpers.GetPixelsFromPoints(UIHelpers.GetHotelShopProductImageHeight());

            this.HotelShopProductOneImageView.Image = null;

            Task.Run(async () =>
            {
                try
                {
                    if (string.IsNullOrEmpty(imageName))
                        return;

                    FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                     .LoadUrl(Urls.GetHotelShopProductImageUrl(imageName, 0, heightPixelsSize))
                     .DownSample(0, heightPixelsSize)
                     .Retry(Constants.ImageRetryAttempts);

                    UIImage uiImageOne = null; //await getImageTask.AsUIImageAsync();

                    if (this.FirstItemId != id)
                        return;

                    if (!isAvailable)
                        uiImageOne = uiImageOne.Grayscale();

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (!this.HotelShopProductOneImageView.IsDisposedOrNull())
                        {
                            this.HotelShopProductOneImageView.Image = uiImageOne;
                            this.HotelShopProductOneImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                        }
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        private void SetImageTwo(string imageName, string id, bool isAvailable)
        {
            int heightPixelsSize = UIHelpers.GetPixelsFromPoints(UIHelpers.GetHotelShopProductImageHeight());

            this.HotelShopProductTwoImageView.Image = null;

            Task.Run(async () =>
            {
                try
                {
                    if (string.IsNullOrEmpty(imageName))
                        return;

                    FFImageLoading.Work.TaskParameter getImageTask = ImageService.Instance
                         .LoadUrl(Urls.GetHotelShopProductImageUrl(imageName, 0, heightPixelsSize))
                         .DownSample(0, heightPixelsSize)
                         .Retry(Constants.ImageRetryAttempts);

                    UIImage uiImageTwo = null; //await getImageTask.AsUIImageAsync();

                    if (!isAvailable)
                        uiImageTwo = uiImageTwo.Grayscale();

                    if (this.SecondItemId != id)
                        return;

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (!this.HotelShopProductTwoImageView.IsDisposedOrNull())
                        {
                            this.HotelShopProductTwoImageView.Image = uiImageTwo;
                            this.HotelShopProductTwoImageView.ContentMode = UIViewContentMode.ScaleAspectFill;
                        }
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        public override void BindSubscriptions()
        {

        }

		public override void DisposeSubscriptions()
        {

        }

        public void SpecialDispose()
        {
            this.HotelShopProductOneImageView?.Dispose();
            this.HotelShopProductOneImageView = null;

            this.HotelShopProductOneTitleLabel?.Dispose();
            this.HotelShopProductOneTitleLabel = null;

            this.HotelShopProductOnePriceLabel?.Dispose();
            this.HotelShopProductOnePriceLabel = null;

            this.HotelShopProductTwoImageView?.Dispose();
            this.HotelShopProductTwoImageView = null;

            this.HotelShopProductTwoTitleLabel?.Dispose();
            this.HotelShopProductTwoTitleLabel = null;

            this.HotelShopProductTwoPriceLabel?.Dispose();
            this.HotelShopProductTwoPriceLabel = null;
        }
    }
}
