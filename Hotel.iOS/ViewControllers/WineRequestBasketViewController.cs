using System;
using System.Linq;
using System.Threading.Tasks;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using UIKit;
using Xamarin.Essentials;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
	public partial class WineRequestBasketViewController : AbstractViewController
	{
		public WineRequestBasketViewController (IntPtr handle) : base (handle)
		{


		}

		public override void ViewDidLoad()
		{
			base.ViewDidLoad();
			Initialize();
		}

		private void Initialize()
        {

        }

		public override void ViewWillAppear(bool animated)
		{
			base.ViewWillAppear(animated);

			this.Title = string.Empty;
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
			var basketCount = ServicesProvider.WineRequestBasket.GetBasketCount();
			if(basketCount==0)
				(UIHelpers.GetCurrentNavigationController() as UINavigationController)?.PopViewController(false);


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
