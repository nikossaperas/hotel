using System;
using System.Threading;
using System.Threading.Tasks;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.iOS.Helpers;
using Hotel.iOS.Services;
using Newtonsoft.Json;
using TTGSnackBar;
using UIKit;
using Xamarin.Essentials;

namespace Hotel.iOS
{
	public partial class WineRequestViewController : AbstractViewController
	{
		private CancellationTokenSource GetBarProductsCTS { get; set; }
		private int? SelectedCategoryIndex { get; set; }
		private HotelBarConfiguration HotelBarConfiguration { get; set; }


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
			//Check the Cache first for the Hotelconfiguration object - if not exists show error and return
			string hotelConfigurationJsonString = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());
			if (string.IsNullOrEmpty(hotelConfigurationJsonString))
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					//Show Snackbar!
					TTGSnackbar messageSnackBar = new TTGSnackbar(iOSConstants.GeneralErrorMessage)
					{
						Duration = TimeSpan.FromSeconds(Constants.AlertShowDurationSeconds),
						BottomMargin = UIHelpers.GetSnackBarBottomMargin()
					};
					messageSnackBar.Show();
				});
				return;
			}
			else
			{
				this.HotelBarConfiguration = (JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationJsonString)).HotelBarConfiguration.Clone();
			}

			var currentLocalTime = iOSUtils.GetCurrentLocalDateTime();
			var barOpeningTime = currentLocalTime.Date.AddHours(this.HotelBarConfiguration.BarOpeningHour).AddMinutes(this.HotelBarConfiguration.BarOpeningMinutes);
			var barClosingTime = currentLocalTime.Date.AddDays(1).AddHours(this.HotelBarConfiguration.BarClosingHour).AddMinutes(this.HotelBarConfiguration.BarClosingMinutes);

			if (!(currentLocalTime >= barOpeningTime && currentLocalTime < barClosingTime))
			{
				ShowBarmanDialog($"Hello! The Bar is open from {this.HotelBarConfiguration.BarOpeningHour.ToString("00")}:{this.HotelBarConfiguration.BarOpeningMinutes.ToString("00")} unntil {this.HotelBarConfiguration.BarClosingHour.ToString("00")}:{this.HotelBarConfiguration.BarClosingMinutes.ToString("00")}.");
				this.SelectedCategoryIndex = null;
				ShowBasket();
				return;
			}

			var barProductsMenu = ServicesProvider.WineRequestBasket.GetMenuModel();
			if (barProductsMenu == null)
            {
				this.WinesCollectionView.Hidden = true;
				ShowBarmanDialog("Welcome!\nGetting you our menu!");

				_ = Task.Run(async () => {

					this.GetBarProductsCTS = new CancellationTokenSource();
					string barProductsJsonString = await iOSUtils.GetJson(Urls.GetBarProductsUrl(), this.GetBarProductsCTS.Token, null);

					if (!string.IsNullOrEmpty(barProductsJsonString))
					{
						ServicesProvider.WineRequestBasket.SetMenuModel(JsonConvert.DeserializeObject<BarProducts>(barProductsJsonString));
						this.SelectedCategoryIndex = default(int);
					}
					else
						this.SelectedCategoryIndex = null;


					MainThread.BeginInvokeOnMainThread(() =>
					{
						if (!UIHelpers.IsViewControllerVisible(this))
							return;

						ShowCategoryProducts();

						if (this.SelectedCategoryIndex != null)
							SetSelectedCategoryButton((int)this.SelectedCategoryIndex);

						ShowBasket();
					});
				});
			}
            else
            {
				this.SelectedCategoryIndex = this.SelectedCategoryIndex ?? default(int);

				ShowCategoryProducts();

				if (this.SelectedCategoryIndex != null)
					SetSelectedCategoryButton((int)this.SelectedCategoryIndex);

				ShowBasket();
			}
		}

		private void ShowBasket()
        {

        }

		private void ShowBarmanDialog(string message)
        {

        }

		public void HideBarManDialog(bool animate = false)
        {

        }

		public override void BindSubscriptions()
		{
            this.CategoryButtonZero.TouchUpInside += CategoryButtonZero_TouchUpInside; ;
			this.CategoryButtonOne.TouchUpInside += CategoryButtonOne_TouchUpInside;
            this.CategoryButtonTwo.TouchUpInside += CategoryButtonTwo_TouchUpInside; ;
            this.CategoryButtonThree.TouchUpInside += CategoryButtonThree_TouchUpInside; ;
		}

        private void CategoryButtonZero_TouchUpInside(object sender, EventArgs e)
        {
			if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 0)
				return;

			ResetSelectedCategoryButton();
			this.SelectedCategoryIndex = 0;
			SetSelectedCategoryButton(0);
			ShowCategoryProducts();
		}

		private void CategoryButtonOne_TouchUpInside(object sender, EventArgs e)
		{
			if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 1)
				return;

			ResetSelectedCategoryButton();
			this.SelectedCategoryIndex = 1;
			SetSelectedCategoryButton(1);
			ShowCategoryProducts();
		}

		private void CategoryButtonTwo_TouchUpInside(object sender, EventArgs e)
		{
			if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 2)
				return;

			ResetSelectedCategoryButton();
			this.SelectedCategoryIndex = 2;
			SetSelectedCategoryButton(2);
			ShowCategoryProducts();
		}

		private void CategoryButtonThree_TouchUpInside(object sender, EventArgs e)
		{
			if (this.SelectedCategoryIndex == null || this.SelectedCategoryIndex == 3)
				return;

			ResetSelectedCategoryButton();
			this.SelectedCategoryIndex = 3;
			SetSelectedCategoryButton(3);
			ShowCategoryProducts();
		}

		private void ShowCategoryProducts()
        {

        }

		private void SetSelectedCategoryButton(int selectedIndex)
		{
			if (this.SelectedCategoryIndex == null)
				return; 

			switch (selectedIndex)
			{
				case 0:
					{
						CategoryButtonZero.TintColor = UIColor.FromCGColor(UIHelpers.GetWhiteColor());
						CategoryButtonZero.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetWhiteColor()), UIControlState.Normal);
						break;
					}
				case 1:
					{
						CategoryButtonOne.TintColor = UIColor.FromCGColor(UIHelpers.GetWhiteColor());
						CategoryButtonOne.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetWhiteColor()), UIControlState.Normal);
						break;
					}
				case 2:
					{
						CategoryButtonTwo.TintColor = UIColor.FromCGColor(UIHelpers.GetWhiteColor());
						CategoryButtonTwo.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetWhiteColor()), UIControlState.Normal);
						break;
					}
				case 3:
					{
						CategoryButtonThree.TintColor = UIColor.FromCGColor(UIHelpers.GetWhiteColor());
						CategoryButtonThree.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetWhiteColor()), UIControlState.Normal);
						break;
					}
				default:
					{
						break;
					}
			}
		}

		private void ResetSelectedCategoryButton()
        {
			if (this.SelectedCategoryIndex == null)
				return;

			switch (this.SelectedCategoryIndex)
			{
				case 0:
					{
						CategoryButtonZero.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());
						CategoryButtonZero.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()), UIControlState.Normal);
						break;
					}
				case 1:
					{
						CategoryButtonOne.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());
						CategoryButtonOne.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()), UIControlState.Normal);
						break;
					}
				case 2:
					{
						CategoryButtonTwo.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());
						CategoryButtonTwo.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()), UIControlState.Normal);
						break;
					}
				case 3:
					{
						CategoryButtonThree.TintColor = UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor());
						CategoryButtonThree.SetTitleColor(UIColor.FromCGColor(UIHelpers.GetPrimaryDarkColor()), UIControlState.Normal);
						break;
					}
				default:
					{
						break;
					}
			}
		}

		public override void DisposeSubscriptions()
		{
			this.CategoryButtonZero.TouchUpInside -= CategoryButtonZero_TouchUpInside;
			this.CategoryButtonOne.TouchUpInside -= CategoryButtonOne_TouchUpInside;
			this.CategoryButtonTwo.TouchUpInside -= CategoryButtonTwo_TouchUpInside;
			this.CategoryButtonThree.TouchUpInside -= CategoryButtonThree_TouchUpInside;

			this.GetBarProductsCTS?.Dispose();
			this.GetBarProductsCTS = null;
		}

		protected override void Dispose(bool disposing)
		{
			//Analytics.TrackEvent($"Disposing {iOSUtils.GetCurrentLocalDateTime().ToString("dd/MM/yyyy HH:mm:ss")} :" + nameof(WineRequestViewController));
			base.Dispose(disposing);
		}
	}
}
