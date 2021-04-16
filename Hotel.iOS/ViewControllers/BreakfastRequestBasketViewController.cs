using System;
using Foundation;
using UIKit;

namespace Hotel.iOS
{
	public partial class BreakfastRequestBasketViewController : AbstractViewController
	{
		public BreakfastRequestBasketViewController (IntPtr handle) : base (handle)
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

			this.Title = "Breakfast Request";
			this.NavigationController.NavigationBar.Hidden = false;

			BindSubscriptions();
			InitFlow();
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

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}
}
