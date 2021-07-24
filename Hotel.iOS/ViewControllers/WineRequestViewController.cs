using System;
using Hotel.iOS.Helpers;
using UIKit;
using Xamarin.Essentials;

namespace Hotel.iOS
{
	public partial class WineRequestViewController : AbstractViewController
	{
		public WineRequestViewController (IntPtr handle) : base (handle)
		{

		}

		public override void ViewDidLoad()
		{
			base.ViewDidLoad();
			Initialize();
		}

		private void Initialize()
        {
			var navigationBarHeight = this.NavigationController.NavigationBar.Frame.Size.Height;
			float statusBarHeight = (float)UIApplication.SharedApplication.StatusBarFrame.Height;
			this.BarmanTopLayoutConstraint.Constant = navigationBarHeight + statusBarHeight;

			var additionalHeight = (navigationBarHeight+statusBarHeight)*0.44; //(1-0.56 = 0.44)

			this.BarLineBottomLayoutConstraint.Constant = (float)additionalHeight;
			this.BarLineTopLayoutConstraint.Constant = (float)additionalHeight;
		}

		public override void ViewWillAppear(bool animated)
		{
			base.ViewWillAppear(animated);

			this.Title = "Wine Request";
			this.NavigationController.NavigationBar.Hidden = false;

			BindSubscriptions();
			InitFlow();
		}

		public override void ViewWillDisappear(bool animated)
		{
			base.ViewWillDisappear(animated);
			DisposeSubscriptions();

			if (this.IsMovingFromParentViewController)
				this.View.DisposeEx();
		}

		public override void Activated()
		{
			BindSubscriptions();
			InitFlow();

			base.Activated();
		}

		public override void DeActivated()
		{
			DisposeSubscriptions();
			base.DeActivated();
		}

		private void InitFlow()
		{


		}

		public override void BindSubscriptions()
		{

		}

		public override void DisposeSubscriptions()
		{

		}

		protected override void Dispose(bool disposing)
		{
			//Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(WineRequestViewController));
			base.Dispose(disposing);
		}
	}
}
