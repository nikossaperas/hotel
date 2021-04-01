using System;
using System.Threading.Tasks;
using FFImageLoading;
using Foundation;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Interfaces;
using Microsoft.AppCenter.Crashes;
using UIKit;
using Xamarin.Essentials;

namespace Hotel.iOS
{
    public partial class BreakfastRequestCategoryItemsTableViewCell : AbstractTableViewCell
    {
        private UITapGestureRecognizer FirstItemGestureRecognizer { get; set; }
        private UITapGestureRecognizer SecondItemGestureRecognizer { get; set; }
        private IOnClickListener ClickListener { get; set; }
        private string FirstItemId { get; set; }
        private string SecondItemId { get; set; }

        public BreakfastRequestCategoryItemsTableViewCell(IntPtr handle) : base(handle)
        {

        }

        public void MakeLayout()
        {
            //Making the Buttons round
            //this.FirstButton.Layer.CornerRadius = 22;
            //this.SecondButton.Layer.CornerRadius = 22;
        }

        public void UpdateContent(BreakfastMenuItemFlatModel firstCategoryItem, BreakfastMenuItemFlatModel secondCategoryItem)
        {
            this.FirstItemId = firstCategoryItem.Id;
            this.FirstLabel.Text = firstCategoryItem.Title;
            SetImageOne(firstCategoryItem.Image, firstCategoryItem.Id);

            this.SecondItemId = secondCategoryItem.Id;
            this.SecondLabel.Text = secondCategoryItem.Title;
            SetImageTwo(secondCategoryItem.Image, secondCategoryItem.Id);
        }

        private void SetImageOne(string imageName, string id)
        {
            Task.Run(async () =>
            {
                try
                {
                    //TODO: Set the place holder image!

                    UIImage imageOneStream = await ImageService.Instance
                         .LoadUrl(Urls.GetBreakfastImageUrl(imageName))
                         .Retry(3)
                         .AsUIImageAsync();
                    
                    if (this.FirstItemId == id)
                    {
                        //UIImage imageOne = UIImage.LoadFromData(NSData.FromStream(imageOneStream));
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            this.FirstButton.SetImage(imageOneStream, UIControlState.Normal);
                            this.FirstButton.ContentMode = UIViewContentMode.ScaleAspectFill;
                        });
                    }
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        private void SetImageTwo(string imageName, string id)
        {
            Task.Run(async () =>
            {
                try
                {
                    //TODO: Set the place holder image!

                    System.IO.Stream imageTwoStream = await ImageService.Instance
                         .LoadUrl(Urls.GetBreakfastImageUrl(imageName))
                         .Retry(3)
                         .AsJPGStreamAsync();

                    if (this.SecondItemId == id)
                    {
                        UIImage imageOne = UIImage.LoadFromData(NSData.FromStream(imageTwoStream));
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            this.SecondButton.SetImage(imageOne, UIControlState.Normal);
                        });
                    }
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        public void SetClickListener(IOnClickListener clickListener)
        {
            this.ClickListener = this.ClickListener ?? clickListener;
        }

        public override void BindSubscriptions()
        {
            MainThread.BeginInvokeOnMainThread(()=> {

                this.FirstStackView.UserInteractionEnabled = true;

                this.FirstItemGestureRecognizer = new UITapGestureRecognizer(() =>
                {
                    this.ClickListener?.OnClick(this.FirstItemId);
                });

                this.FirstStackView.AddGestureRecognizer(this.FirstItemGestureRecognizer);

            });

            
            this.SecondItemGestureRecognizer = new UITapGestureRecognizer(() =>
            {
                this.ClickListener?.OnClick(this.SecondItemId);
            });

            this.SecondStackView.AddGestureRecognizer(this.SecondItemGestureRecognizer);

            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            if(this.FirstItemGestureRecognizer!=null)
               this.FirstStackView?.RemoveGestureRecognizer(this.FirstItemGestureRecognizer);

            if (this.SecondItemGestureRecognizer != null)
                this.SecondStackView?.RemoveGestureRecognizer(this.SecondItemGestureRecognizer);

            this.ClickListener = null;
            base.DisposeSubscriptions();
        }
    }
}
