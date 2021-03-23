using System;

namespace Hotel.iOS
{
	public partial class BreakfastRequestViewController : AbstractViewController
	{
		public BreakfastRequestViewController (IntPtr handle) : base (handle)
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
            if (this.NavigationController.NavigationBar.TopItem != null)
            {
                this.NavigationController.NavigationBar.TopItem.Title = "Back";
            }

            BindSubscriptions();
            InitBreakfastRequestFlow();
        }

        private void InitBreakfastRequestFlow()
        {

        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public override void BindSubscriptions()
        {
            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            base.DisposeSubscriptions();
        }

        public override void Activated()
        {
            BindSubscriptions();
            InitBreakfastRequestFlow();

            base.Activated();
        }

        public override void DeActivated()
        {
            DisposeSubscriptions();
            base.DeActivated();
        }
    }
}
