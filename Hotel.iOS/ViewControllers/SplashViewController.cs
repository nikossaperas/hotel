using Hotel.iOS.Helpers;
using System;
using System.Threading;
using System.Threading.Tasks;
using UIKit;
using Framework.Models;
using Framework.Helpers;
using Xamarin.Essentials;
using Microsoft.AppCenter.Crashes;
using Microsoft.AppCenter;
using Microsoft.AppCenter.Analytics;
using Hotel.iOS.Services;
using Framework.Common;

namespace Hotel.iOS
{
    public partial class SplashViewController : AbstractViewController
    {
        private CancellationTokenSource _getHouseModelsCts;

        private ClickRegulator initFlowClickRegulator;

        public SplashViewController(IntPtr handle) : base(handle)
        {

        }

        public override void ViewDidDisappear(bool animated)
        {
            DisposeSubscriptions();
            base.ViewDidDisappear(animated);
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitFlow();
            base.Activated();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            BindSubscriptions();
            InitFlow();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        public override void ViewWillDisappear(bool animated)
        {
            base.ViewWillDisappear(animated);
            DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            if (this.initFlowClickRegulator == null)
                this.initFlowClickRegulator = new ClickRegulator();
            
            base.BindSubscriptions();
        }

        private void InitFlow()
        {
            if (this.initFlowClickRegulator.GetAndSet(nameof(SplashViewController)))
                return;

            StartUpActivityIndicator.Hidden = false;
            StartUpActivityIndicator.StartAnimating();

            StartUpLabel.Hidden = true;

            this._getHouseModelsCts = new CancellationTokenSource();

            Task.Run(async () =>
            {
                try
                {
                    string reservationCodeFromInstallReferer = null;
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        reservationCodeFromInstallReferer = Clipboard.HasText ? await Clipboard.GetTextAsync() : null;
                    });

                    await VerifyReservationFromInstallReferrer(reservationCodeFromInstallReferer);
                    await CheckECheckInSubmition();

                    string hotelConfigurationJsonString = await iOSUtils.GetJson(Urls.GetHotelConfiguration(), this._getHouseModelsCts.Token, minutesTimeout: 2);
                    if (!string.IsNullOrEmpty(hotelConfigurationJsonString))
                    {
                        ServicesProvider.Cache.Set(Enums.CacheItem.HotelConfiguration.ToString(), hotelConfigurationJsonString, TimeSpan.FromDays(365));

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            StartUpActivityIndicator.StopAnimating();
                            StartUpActivityIndicator.Hidden = true;
                            GoToMainController();
                        });
                    }
                    else
                    {
                        bool cancelationRequested = this._getHouseModelsCts?.IsCancellationRequested ?? false;

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            StartUpActivityIndicator.StopAnimating();
                            StartUpActivityIndicator.Hidden = true;
                            StartUpLabel.Hidden = false;
                            StartUpLabel.Text = cancelationRequested ? "" : iOSConstants.GeneralErrorMessage;
                        });
                    }
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
                finally
                {
                    this.initFlowClickRegulator?.Reset(nameof(SplashViewController));
                }
            });
        }

        public override void RegainedInternetAccessAction()
        {
            InitFlow();
        }

        private async Task VerifyReservationFromInstallReferrer(string reservationCode)
        {
            try
            {
                bool validReservation = await ServicesProvider.Account.ValidReservation();
                if (validReservation)
                    return;

                if (string.IsNullOrEmpty(reservationCode))
                    return;

                string installationId = (await AppCenter.GetInstallIdAsync()).ToString();
                string jsonStringResult = await iOSUtils.GetJson(Urls.GetVerifyReservationUrl(reservationCode, installationId), CancellationToken.None);

                if (!string.IsNullOrEmpty(jsonStringResult))
                {
                    Authorization authorizationModel = Newtonsoft.Json.JsonConvert.DeserializeObject<Authorization>(jsonStringResult);

                    await SecureStorage.SetAsync("ServerAPIToken", authorizationModel.ServerAPIToken);
                    await SecureStorage.SetAsync("FirebaseUserEmail", authorizationModel.FirebaseUserEmail);
                    await SecureStorage.SetAsync("FirebaseUserPassword", authorizationModel.FirebaseUserPassword);
                    await SecureStorage.SetAsync("StripePublicToken", authorizationModel.StripePublicToken);
                    await SecureStorage.SetAsync("ReservationCode", reservationCode);
                    await SecureStorage.SetAsync("CheckinDate", authorizationModel.CheckinDate);
                    await SecureStorage.SetAsync("CheckoutDate", authorizationModel.CheckoutDate);
                    await SecureStorage.SetAsync("RoomNumber", authorizationModel.RoomNumber);

                    _ = Task.Run(async () =>
                    {
                        try
                        {
                            await ServicesProvider.FirebaseClient.Authorize();
                        }
                        catch (Exception ex)
                        {
                            Crashes.TrackError(ex);
                        }

                        try
                        {
                            await Clipboard.SetTextAsync(string.Empty);
                        }
                        catch (Exception ex)
                        {
                            Crashes.TrackError(ex);
                        }
                    });
                }

            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private async Task CheckECheckInSubmition()
        {
            try
            {
                await ServicesProvider.ECheckInService.CheckECheckInSubmition();
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public override void DisposeSubscriptions()
        {
            this._getHouseModelsCts?.Cancel(true);
            this.initFlowClickRegulator?.Dispose();
            this.initFlowClickRegulator = null;
            base.DisposeSubscriptions();
        }

        private void GoToMainController()
        {
            this._getHouseModelsCts = null;

            MainController mainController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.MainController.ToString()) as MainController;
            if (UIApplication.SharedApplication.Delegate is AppDelegate appDelegate)
                appDelegate.Window.RootViewController = mainController;
        }
    }
}