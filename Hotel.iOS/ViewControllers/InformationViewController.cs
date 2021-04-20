using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Framework.Common;
using Hotel.iOS.Helpers;
using UIKit;

namespace Hotel.iOS
{
	public partial class InformationViewController : AbstractViewController
	{
		private IDisposable _TransportationClickObservable;
		private IDisposable _SouvenirsClickObservable;
		private IDisposable _MouseumsClickObservable;
		private IDisposable _RestaurantsClickObservable;
		private iOSEnums.InfoOptions? _SelectedOption;

		public InformationViewController(IntPtr handle) : base(handle)
		{

		}

		public override void ViewDidLoad()
		{
			base.ViewDidLoad();
			Initialize();
		}

		private void Initialize()
		{
			var borderColor = UIHelpers.GetCGColorFromRGB(27f,49f,71f);
			var borderWidth = 1.0f;

            //Restaurants
			this.RestaurantsUIButton.Layer.BorderColor = borderColor;
			this.RestaurantsUIButton.Layer.BorderWidth = borderWidth;

			this.RestaurantsUILabel.Layer.BorderColor = borderColor;
			this.RestaurantsUILabel.Layer.BorderWidth = borderWidth;
			
			this.RestaurantsBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.bottom, borderWidth);
			this.RestaurantsBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.left, borderWidth);
			this.RestaurantsBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.right, borderWidth);

			//Museums
			this.MuseumsUIButton.Layer.BorderColor = borderColor;
			this.MuseumsUIButton.Layer.BorderWidth = borderWidth;
            this.MuseumsUILabel.Layer.BorderColor = borderColor;
            this.MuseumsUILabel.Layer.BorderWidth = borderWidth;
            this.MuseumsBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.bottom, borderWidth);
            this.MuseumsBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.left, borderWidth);
            this.MuseumsBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.right, borderWidth);

            //Souvenirs
            this.SouvenirsUIButton.Layer.BorderColor = borderColor;
            this.SouvenirsUIButton.Layer.BorderWidth = borderWidth;
            this.SouvenirsUILabel.Layer.BorderColor = borderColor;
            this.SouvenirsUILabel.Layer.BorderWidth = borderWidth;
            this.SouvenirsBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.bottom, borderWidth);
            this.SouvenirsBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.left, borderWidth);
            this.SouvenirsBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.right, borderWidth);

            //Transportation            
            this.TransportationUIButton.Layer.BorderColor = borderColor;
            this.TransportationUIButton.Layer.BorderWidth = borderWidth;
            this.TransportationUILabel.Layer.BorderColor = borderColor;
            this.TransportationUILabel.Layer.BorderWidth = borderWidth;
            this.TransportationBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.bottom, borderWidth);
			this.TransportationBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.left, borderWidth);
			this.TransportationBottomUIView.AddBorder(borderColor, UIHelpers.BorderSide.right, borderWidth);            
        }

		public override void ViewWillAppear(bool animated)
		{
			base.ViewWillAppear(animated);

			this.NavigationController.NavigationBar.Hidden = true;			
			
			BindSubscriptions();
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

		public override void ViewWillDisappear(bool animated)
		{

			UIBarButtonItem backButton = new UIBarButtonItem("Information", UIBarButtonItemStyle.Bordered, null, null);
			backButton.SetTitleTextAttributes(new UITextAttributes { TextColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27, 49, 71))},UIControlState.Normal);
			backButton.TintColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27, 49, 71));
			this.NavigationItem.BackBarButtonItem = backButton;

			base.ViewWillDisappear(animated);
		}

		public override void ViewDidDisappear(bool animated)
		{
			base.ViewDidDisappear(animated);
			DisposeSubscriptions();
		}

		public override void BindSubscriptions()
		{	
			this.MuseumsUIButton.Tag = (int)iOSEnums.InfoOptions.Museums;
			_MouseumsClickObservable = GetButtonClickObservable(this.MuseumsUIButton);
            			
			RestaurantsUIButton.Tag = (int)iOSEnums.InfoOptions.Restaurants;
			_RestaurantsClickObservable = GetButtonClickObservable(this.RestaurantsUIButton);
            			
			this.SouvenirsUIButton.Tag = (int)iOSEnums.InfoOptions.Souvenirs;
			_SouvenirsClickObservable = GetButtonClickObservable(this.SouvenirsUIButton);
            			
			this.TransportationUIButton.Tag = (int)iOSEnums.InfoOptions.Transportation;
			_TransportationClickObservable = GetButtonClickObservable(this.TransportationUIButton);

			base.BindSubscriptions();
		}

		private IDisposable GetButtonClickObservable(UIButton button)
		{
			return Observable.FromEventPattern(
					handler => button.TouchUpInside += handler,
					handler => button.TouchUpInside -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: obj =>
				{
					//TODO:Remove this!
					//GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced);
					//GC.WaitForPendingFinalizers();
					//GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced);
					//return;

					var tag = (obj.Sender as UIButton)?.Tag;

					if(tag==null)
						return;

					//Goto InformationItemsViewController
					var currentNavigationController = UIHelpers.GetCurrentNavigationController();
					if (currentNavigationController.Title == iOSEnums.NavigationControllers.MykonosUINavigationController.ToString())
					{
						var targetViewController = UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.InformationItemsViewController.ToString());
						
						if (!(targetViewController is InformationItemsViewController informationItemsViewController))
						   return;

                        this._SelectedOption = (iOSEnums.InfoOptions)(int)tag;
						informationItemsViewController.Option = (iOSEnums.InfoOptions)this._SelectedOption;

						(currentNavigationController as UINavigationController)?.PushViewController(targetViewController, true);
					}
				});
		}

		public override void DisposeSubscriptions()
		{
			_TransportationClickObservable?.Dispose();
			_SouvenirsClickObservable?.Dispose();
			_MouseumsClickObservable?.Dispose();
			_RestaurantsClickObservable?.Dispose();

			base.DisposeSubscriptions();
		}
	}
}