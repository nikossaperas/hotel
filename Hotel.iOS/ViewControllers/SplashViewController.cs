using Hotel.iOS.Helpers;
using System;
using System.Collections.Generic;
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
            VerifyReservationFromInstallReferrer();
            BindSubscriptions();
            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }

        public override void BindSubscriptions()
        {
            StartUpActivityIndicator.Hidden = false;
            StartUpActivityIndicator.StartAnimating();

            StartUpLabel.Hidden = true;

            this._getHouseModelsCts = new CancellationTokenSource();

            Task.Run(async () =>
            {
                string roomsJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.RoomsModel.ToString());
                if(!string.IsNullOrEmpty(roomsJsonString))
                {
                    ServicesProvider.StaticDataHolder.AddStaticObject(iOSEnums.StaticObjectsKeys.HouseModels.ToString(), Newtonsoft.Json.JsonConvert.DeserializeObject<List<House>>(roomsJsonString));
                    
                    InvokeOnMainThread(() =>
                    {
                        StartUpActivityIndicator.StopAnimating();
                        StartUpActivityIndicator.Hidden = true;
                        GoToMainController();
                    });

                    return;
                }

                roomsJsonString = await iOSUtils.GetJson(Urls.GetLiteralsUrl(), this._getHouseModelsCts.Token, minutesTimeout: 2);
                if (!string.IsNullOrEmpty(roomsJsonString))
                {
                    ServicesProvider.Cache.Set(Enums.CacheItem.RoomsModel.ToString(), roomsJsonString, iOSUtils.GetTimespanUntilStaticContentExpiration());
                    ServicesProvider.StaticDataHolder.AddStaticObject(iOSEnums.StaticObjectsKeys.HouseModels.ToString(), Newtonsoft.Json.JsonConvert.DeserializeObject<List<House>>(roomsJsonString));

                    InvokeOnMainThread(() =>
                    {
                        StartUpActivityIndicator.StopAnimating();
                        StartUpActivityIndicator.Hidden = true;
                        GoToMainController();
                    });
                }
                else
                {
                    bool cancelationRequested = this._getHouseModelsCts?.IsCancellationRequested ?? false;

                    InvokeOnMainThread(() =>
                    {
                        StartUpActivityIndicator.StopAnimating();
                        StartUpActivityIndicator.Hidden = true;
                        StartUpLabel.Hidden = false;
                        StartUpLabel.Text = cancelationRequested ? "" : iOSConstants.GeneralErrorMessage;
                    });
                }
            });
        }

        private void VerifyReservationFromInstallReferrer()
        {
            try
            {
                Task.Run(async () =>
                {
                    string reservationCode = Clipboard.HasText ? await Clipboard.GetTextAsync() : string.Empty;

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
                        await SecureStorage.SetAsync("Email", authorizationModel.Email);
                        await SecureStorage.SetAsync("RoomNumber", authorizationModel.RoomNumber);

                        _ = Task.Run(async () =>
                        {
                            try
                            {
                                await ServicesProvider.FirebaseClient.Authorize();
                            }
                            catch(Exception ex)
                            {
                                Crashes.TrackError(ex);                                
                            }

                            try
                            {
                                await Clipboard.SetTextAsync(string.Empty);
                            }
                            catch(Exception ex)
                            {
                                Crashes.TrackError(ex);
                            }
                        });
                    }
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public override void DisposeSubscriptions()
        {
            this._getHouseModelsCts?.Cancel(true);
            this._getHouseModelsCts = null;
        }

        private void GoToMainController()
        {
            MainController mainController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.MainController.ToString()) as MainController;
            if (UIApplication.SharedApplication.Delegate is AppDelegate appDelegate)
                appDelegate.Window.RootViewController = mainController;
        }
    }
}