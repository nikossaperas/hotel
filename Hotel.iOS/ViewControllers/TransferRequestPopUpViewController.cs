using System;
using Foundation;
using Framework.Helpers;
using Hotel.iOS.Helpers;
using Hotel.iOS.Interfaces;
using Hotel.iOS.Models;
using Microsoft.AppCenter.Crashes;
using UIKit;

namespace Hotel.iOS
{
    public partial class TransferRequestPopUpViewController : UIViewController, IDisposableViewController
    {
        private IOnClickListener ClickListener { get; set; }
        private ClickRegulator ClickRegulator;

        public TransferRequestPopUpViewController(IntPtr handle) : base(handle)
        {
        }

        public static TransferRequestPopUpViewController Create()
        {
            if (!(UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.TransferRequestPopUpViewController.ToString()) is TransferRequestPopUpViewController transferRequestPopUpViewController))
                return null;

            transferRequestPopUpViewController.ModalPresentationStyle = UIModalPresentationStyle.OverCurrentContext;
            transferRequestPopUpViewController.ModalTransitionStyle = UIModalTransitionStyle.CrossDissolve;
            transferRequestPopUpViewController.View.BackgroundColor = UIColor.Black.ColorWithAlpha((nfloat)0.75);

            return transferRequestPopUpViewController;
        }

        public void Show(IOnClickListener clickListener)
        {
            this.ClickListener = clickListener;

            var currentNavigationController = UIHelpers.GetCurrentNavigationController();

            if (currentNavigationController == null)
                return;

            currentNavigationController.PresentViewController(this, true, null);
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            BindSubscriptions();
        }

        private void Initialize()
        {
            this.PassengersCountUILabel.Text = 1.ToString();
            this.LaguageCountUILabel.Text = 0.ToString();
        }

        public void Activated()
        {
            BindSubscriptions();
        }

        private void BindSubscriptions()
        {
            this.ClickRegulator = new ClickRegulator();

            this.AddPassengerUIButton.TouchUpInside += AddPassengerUIButton_TouchUpInside;
            this.RemovePassengerUIButton.TouchUpInside += RemovePassengerUIButton_TouchUpInside;

            this.AddLaguageUIButton.TouchUpInside += AddLaguageUIButton_TouchUpInside;
            this.RemoveLaguageUIButton.TouchUpInside += RemoveLaguageUIButton_TouchUpInside;

            this.OkUIButton.TouchUpInside += OkUIButton_TouchUpInside;

        }

        private void OkUIButton_TouchUpInside(object sender, EventArgs e)
        {
            this.ClickListener.OnClick(new TransferRequestPopUpModel { Laguage = int.Parse(this.LaguageCountUILabel.Text), Passengers = int.Parse(this.PassengersCountUILabel.Text)});
            this.DismissViewController(true,null);
        }

        private void RemoveLaguageUIButton_TouchUpInside(object sender, EventArgs e)
        {
            try
            {
                if (this.ClickRegulator.GetAndSet(nameof(TransferRequestPopUpViewController)))
                    return;

                var currentLaguageValue = int.Parse(this.LaguageCountUILabel.Text);

                if (currentLaguageValue == 0)
                    return;
                else
                    this.LaguageCountUILabel.Text = (currentLaguageValue - 1).ToString();
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                this.ClickRegulator?.Reset(nameof(TransferRequestPopUpViewController));
            }
        }

        private void AddLaguageUIButton_TouchUpInside(object sender, EventArgs e)
        {
            try
            {
                if (this.ClickRegulator.GetAndSet(nameof(TransferRequestPopUpViewController)))
                    return;

                var currentLaguageValue = int.Parse(this.LaguageCountUILabel.Text);

                this.LaguageCountUILabel.Text = (currentLaguageValue + 1).ToString();
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                this.ClickRegulator?.Reset(nameof(TransferRequestPopUpViewController));
            }
        }

        private void RemovePassengerUIButton_TouchUpInside(object sender, EventArgs e)
        {
            try
            {
                if (this.ClickRegulator.GetAndSet(nameof(TransferRequestPopUpViewController)))
                    return;

                var currentPassengersValue = int.Parse(this.PassengersCountUILabel.Text);

                if (currentPassengersValue == 1)
                    return;
                else
                    this.PassengersCountUILabel.Text = (currentPassengersValue - 1).ToString();
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                this.ClickRegulator?.Reset(nameof(TransferRequestPopUpViewController));
            }
        }

        private void AddPassengerUIButton_TouchUpInside(object sender, EventArgs e)
        {
            try
            {
                if (this.ClickRegulator.GetAndSet(nameof(TransferRequestPopUpViewController)))
                    return;

                var currentPassengersValue = int.Parse(this.PassengersCountUILabel.Text);

                this.PassengersCountUILabel.Text = (currentPassengersValue + 1).ToString();
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                this.ClickRegulator?.Reset(nameof(TransferRequestPopUpViewController));
            }
        }

        public void DeActivated()
        {
            DisposeSubscriptions();
        }

        private void DisposeSubscriptions()
        {
            this.ClickListener = null;

            this.AddPassengerUIButton.TouchUpInside -= AddPassengerUIButton_TouchUpInside;
            this.RemovePassengerUIButton.TouchUpInside -= RemovePassengerUIButton_TouchUpInside;

            this.AddLaguageUIButton.TouchUpInside -= AddLaguageUIButton_TouchUpInside;
            this.RemoveLaguageUIButton.TouchUpInside -= RemoveLaguageUIButton_TouchUpInside;

            this.OkUIButton.TouchUpInside -= OkUIButton_TouchUpInside;

            this.ClickRegulator?.Dispose();
            this.ClickRegulator = null;
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        public override void DismissViewController(bool animated, Action completionHandler)
        {
            this.ClickListener = null;

            this.AddPassengerUIButton.TouchUpInside -= AddPassengerUIButton_TouchUpInside;
            this.RemovePassengerUIButton.TouchUpInside -= RemovePassengerUIButton_TouchUpInside;

            this.AddLaguageUIButton.TouchUpInside -= AddLaguageUIButton_TouchUpInside;
            this.RemoveLaguageUIButton.TouchUpInside -= RemoveLaguageUIButton_TouchUpInside;

            this.OkUIButton.TouchUpInside -= OkUIButton_TouchUpInside;

            this.ClickRegulator?.Dispose();
            this.ClickRegulator = null;

            base.DismissViewController(animated, completionHandler);
        }
    }
}
