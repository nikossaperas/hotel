using IlianthosHouses.Helpers;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using IlianthosHouses.Models;
using UIKit;

namespace IlianthosHouses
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

			_ = Task.Factory.StartNew(async () =>
	        {
		        var jsonResult = await Utils.GetJson(UIHelpers.GetHouseModelsUrl(), this._getHouseModelsCts.Token,minutesTimeout:2);
		        if (!string.IsNullOrEmpty(jsonResult))
		        {
			        ServicesProvider.StaticDataHolder.AddStaticObject(Enums.StaticObjectsKeys.HouseModels.ToString(), Newtonsoft.Json.JsonConvert.DeserializeObject<List<House>>(jsonResult));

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
				        StartUpLabel.Text = cancelationRequested?"":Constants.GeneralErrorMessage;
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
            MainController mainController = UIStoryboard.FromName(Enums.Storyboards.Main.ToString(), null).InstantiateViewController(Enums.Controllers.MainController.ToString()) as MainController;
            if(UIApplication.SharedApplication.Delegate is AppDelegate appDelegate)
               appDelegate.Window.RootViewController = mainController;
        }
    }
}