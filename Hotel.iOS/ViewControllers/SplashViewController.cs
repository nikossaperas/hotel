using Hotel.iOS.Helpers;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UIKit;
using Framework.Models;
using Framework.Helpers;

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
            			
			this._getHouseModelsCts?.Cancel();
			this._getHouseModelsCts?.Dispose();
			this._getHouseModelsCts = new CancellationTokenSource();

			Task.Run(async () =>
	        {
		        var jsonResult = await Helpers.iOSUtils.GetJson(Urls.GetLiteralsUrl(), this._getHouseModelsCts.Token,minutesTimeout:2);
		        if (!string.IsNullOrEmpty(jsonResult))
		        {
			        ServicesProvider.StaticDataHolder.AddStaticObject(iOSEnums.StaticObjectsKeys.HouseModels.ToString(), Newtonsoft.Json.JsonConvert.DeserializeObject<List<House>>(jsonResult));

			        InvokeOnMainThread(() =>
			        {
				        StartUpActivityIndicator.StopAnimating();
				        StartUpActivityIndicator.Hidden = true;
				        GoToMainController();
			        });
		        }
		        else
		        {
					bool cancelationRequested = this._getHouseModelsCts?.IsCancellationRequested??false;

			        InvokeOnMainThread(() =>
			        {
				        StartUpActivityIndicator.StopAnimating();
				        StartUpActivityIndicator.Hidden = true;
				        StartUpLabel.Hidden = false;
				        StartUpLabel.Text = cancelationRequested?"": iOSConstants.GeneralErrorMessage;
			        });
		        }
	        });
		}

        public override void DisposeSubscriptions()
        {
            this._getHouseModelsCts?.Cancel();			
        }

        private void GoToMainController()
        {
            MainController mainController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.MainController.ToString()) as MainController;
            if(UIApplication.SharedApplication.Delegate is AppDelegate appDelegate)
               appDelegate.Window.RootViewController = mainController;
        }
    }
}