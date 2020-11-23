using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Support.V4.View;
using Android.Support.V4.Widget;
using Android.Support.V7.App;
using Android.Views;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Android.Runtime;
using Xamarin.Essentials;
using FFImageLoading;
using Android.Gms.Common;
using Android.Support.V7.Widget;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Google.Android.Material.Navigation;
using Microsoft.AppCenter.Analytics;
using Hotel.Droid.Fragments;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Fragment = Android.Support.V4.App.Fragment;
using FragmentTransaction = Android.Support.V4.App.FragmentTransaction;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme.NoActionBar", ScreenOrientation = ScreenOrientation.Portrait)]
	public class MainActivity : AbstractActivity, NavigationView.IOnNavigationItemSelectedListener
	{
		public List<House> HousesModel;
		private IMenuItem PartnerAdministrationMenuItem;
		private ActionBarDrawerToggle DrawerListener;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			//Set the locale
			//base.SetLocale();

			SetContentView(Resource.Layout.activity_main);

			if (IsPlayServicesAvailable())
				CreateNotificationChannel();

			if (savedInstanceState == null)
			{
				this.SupportFragmentManager.BeginTransaction().Replace(Resource.Id.fragment_container, new IlianthosHousesFragment()).Commit();
			}
		}

		private async Task InitModel()
		{
			string jsonModel = this.Intent.GetStringExtra("housesModel");
			if (string.IsNullOrEmpty(jsonModel))
			{
				jsonModel = await SecureStorage.GetAsync("housesModel");
				this.HousesModel = Newtonsoft.Json.JsonConvert.DeserializeObject<List<House>>(jsonModel);
			}
			else
			{
				this.HousesModel = Newtonsoft.Json.JsonConvert.DeserializeObject<List<House>>(jsonModel);
				await SecureStorage.SetAsync("housesModel", jsonModel);
			}
		}

		private async Task Init()
		{
			this.ParentView = FindViewById<View>(Resource.Id.drawer_layout);

			await InitModel();

			Toolbar toolbar = FindViewById<Toolbar>(Resource.Id.toolbar);
			SetSupportActionBar(toolbar);

			DrawerLayout drawer = FindViewById<DrawerLayout>(Resource.Id.drawer_layout);

			if (this.DrawerListener != null)
			{
				drawer.RemoveDrawerListener(this.DrawerListener);
			}
			this.DrawerListener = new ActionBarDrawerToggle(this, drawer, toolbar, Resource.String.navigation_drawer_open, Resource.String.navigation_drawer_close);
			drawer.AddDrawerListener(this.DrawerListener);
			this.DrawerListener.SyncState();

			NavigationView navigationView = FindViewById<NavigationView>(Resource.Id.nav_view);
			
			//Making the Group Titles Bold
			IMenuItem ilianthosHousesGroupTitle = navigationView?.Menu.FindItem(Resource.Id.nav_group_title_ilianthos_houses);
			ilianthosHousesGroupTitle?.SetTitle(UIHelper.GetBoldString(ilianthosHousesGroupTitle.TitleFormatted?.ToArray()??new char[]{}));

			IMenuItem thingsToDoGroupTitle = navigationView?.Menu.FindItem(Resource.Id.nav_group_title_things_to_do);
			thingsToDoGroupTitle?.SetTitle(UIHelper.GetBoldString(thingsToDoGroupTitle.TitleFormatted?.ToArray()??new char[]{}));

			IMenuItem reservationsDoGroupTitle = navigationView?.Menu.FindItem(Resource.Id.nav_group_title_reservations);
			reservationsDoGroupTitle?.SetTitle(UIHelper.GetBoldString(reservationsDoGroupTitle.TitleFormatted?.ToArray()??new char[]{}));

			IMenuItem servicesGroupTitle = navigationView?.Menu.FindItem(Resource.Id.nav_group_title_services);
			servicesGroupTitle?.SetTitle(UIHelper.GetBoldString(servicesGroupTitle.TitleFormatted?.ToArray()??new char[]{}));

			navigationView?.SetNavigationItemSelectedListener(this);
			
			SetToolBarTitle(DroidUtils.GetPageTitle(GetCurrentPage()));
			
			//PreLoadImages();
		}

		public bool IsPlayServicesAvailable()
		{
			int resultCode = GoogleApiAvailability.Instance.IsGooglePlayServicesAvailable(this);
			if (resultCode != ConnectionResult.Success)
			{
				Analytics.TrackEvent(GoogleApiAvailability.Instance.IsUserResolvableError(resultCode)
					? $"Notifications-{GoogleApiAvailability.Instance.GetErrorString(resultCode)}"
					: $"Notifications-Device Not supported");
				return false;
			}

			return true;
		}

		private void CreateNotificationChannel()
		{
			if (Build.VERSION.SdkInt < BuildVersionCodes.O)
			{
				// Notification channels are new in API 26 (and not a part of the
				// support library). There is no need to create a notification
				// channel on older versions of Android.
				return;
			}

			string channelName = "NotificationsChannel";
			string channelDescription = string.Empty;
			NotificationChannel channel = new NotificationChannel("NotificationsChannel", channelName, NotificationImportance.Default)
			{
				Description = channelDescription
			};

			NotificationManager notificationManager = (NotificationManager)GetSystemService(NotificationService);
			notificationManager?.CreateNotificationChannel(channel);
		}

		public override void OnBackPressed()
		{
			DrawerLayout drawer = FindViewById<DrawerLayout>(Resource.Id.drawer_layout);
			if (drawer!=null && drawer.IsDrawerOpen(GravityCompat.Start))
			{
				drawer.CloseDrawer(GravityCompat.Start);
			}
			else
			{
				if (GetCurrentPage() != (int)DroidPages.IlianthosHouses)
				{

					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.IlianthosHouses));
					this.SupportFragmentManager.BeginTransaction().Replace(Resource.Id.fragment_container, new IlianthosHousesFragment()).Commit();
					SaveCurrentSelectedPage();

					//ReclaimMemory();
				}
				else
				{
					base.OnBackPressed();
				}
			}
		}

		public bool OnNavigationItemSelected(IMenuItem item)
		{
			ShowPage(item.ItemId);

			DrawerLayout drawer = FindViewById<DrawerLayout>(Resource.Id.drawer_layout);
			drawer?.CloseDrawer(GravityCompat.Start);
			return true;
		}

		private void ShowPage(int id)
		{
			int newPage = GetCurrentDisplayPageFromLayoutId(id);

			if ((int)GetCurrentPage() == newPage)
				return;
			FragmentTransaction fragmentTransaction;
			switch (newPage)
			{
				//https://stackoverflow.com/questions/23421701/how-to-apply-a-fade-in-fade-out-animation-when-replacing-a-fragment
				//https://stackoverflow.com/questions/3337513/what-are-the-actual-ms-time-values-for-androids-animtime-constants

				case (int)DroidPages.IlianthosHouses:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.IlianthosHouses));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new IlianthosHousesFragment()).Commit();
					break;
				case (int)DroidPages.Helios:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Helios));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new HeliosFragment()).Commit();
					break;
				case (int)DroidPages.Anthos:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Anthos));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new AnthosFragment()).Commit();
					break;
				case (int)DroidPages.Faethon:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Faethon));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new FaethonFragment()).Commit();
					break;
				case (int)DroidPages.ThingsToDo:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.ThingsToDo));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new ThingsToDoFragment()).Commit();
					break;
				case (int)DroidPages.Events:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Events));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new EventsFragment()).Commit();
					break;
				case (int)DroidPages.Map:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Map));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new ThingsToDoMapFragment()).Commit();
					break;
				case (int)DroidPages.Info:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Info));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new InfoFragment()).Commit();
					break;
				case (int)DroidPages.VerifyReservation:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.VerifyReservation));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new VerifyReservationFragment()).Commit();
					break;
				case (int)DroidPages.RequestedServices:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.RequestedServices));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new RequestedServicesFragment()).Commit();
					break;
				case (int)DroidPages.RoomServices:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.RoomServices));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new RoomServicesFragment()).Commit();
					break;
				case (int)DroidPages.HotelServices:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.HotelServices));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new HotelServicesFragment()).Commit();
					break;
				case (int)DroidPages.VerifyPartner:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.VerifyPartner));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new VerifyPartnerFragment()).Commit();
					break;
				case (int)DroidPages.Administration:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Administration));
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.SetCustomAnimations(Resource.Animation.custom_fade_in, Resource.Animation.custom_fade_out);
					fragmentTransaction.Replace(Resource.Id.fragment_container, new AdministrationFragment()).Commit();
					break;
			}
			
			//ReclaimMemory();

			SaveCurrentSelectedPage();
		}

		private int GetCurrentDisplayPageFromLayoutId(int layoutId)
		{
			switch (layoutId)
			{
				case Resource.Id.nav_ilianthos_houses:
					return (int)DroidPages.IlianthosHouses;
				case Resource.Id.nav_helios:
					return (int)DroidPages.Helios;
				case Resource.Id.nav_anthos:
					return (int)DroidPages.Anthos;
				case Resource.Id.nav_faethon:
					return (int)DroidPages.Faethon;
				case Resource.Id.nav_thingstodo:
					return (int)DroidPages.ThingsToDo;
				case Resource.Id.nav_events:
					return (int)DroidPages.Events;
				case Resource.Id.nav_thingstodomap:
					return (int)DroidPages.Map;
				case Resource.Id.nav_info:
					return (int)DroidPages.Info;
				case Resource.Id.nav_verify_reservation:
					return (int)DroidPages.VerifyReservation;
				case Resource.Id.nav_requested_services:
					return (int)DroidPages.RequestedServices;
				case Resource.Id.nav_room_services:
					return (int)DroidPages.RoomServices;
				case Resource.Id.nav_hotel_services:
					return (int)DroidPages.HotelServices;
				case Resource.Id.nav_partners:
					return (int)DroidPages.VerifyPartner;
				case Resource.Id.nav_administration:
					return (int)DroidPages.Administration;
				default:
					return (int)DroidPages.IlianthosHouses;
			}
		}

		public override bool OnCreateOptionsMenu(IMenu menu)
		{
			MenuInflater.Inflate(Resource.Menu.menu_main, menu);

			PartnerAdministrationMenuItem = menu.FindItem(Resource.Id.nav_administration);
			PartnerAdministrationMenuItem?.SetVisible(false);

			UpdateMenuForPartner();

			return true;
		}

		public override bool OnOptionsItemSelected(IMenuItem item)
		{
			int id = item.ItemId;
			switch (id)
			{
				case Resource.Id.action_settings:
					{
						Intent settingsActivityIntent = new Intent(Application.Context, typeof(SettingsActivity));
						this.StartActivity(settingsActivityIntent);
						return true;
					}
				case Resource.Id.nav_partners:
				case Resource.Id.nav_administration:
					ShowPage(id);
					return true;
				default:
					return base.OnOptionsItemSelected(item);
			}
		}

		public DroidPages GetCurrentPage()
		{
			var currentFragments = this.SupportFragmentManager.Fragments.Where(fragment => fragment != null && fragment.IsVisible && fragment is AbstractFragment).ToList();

			Fragment currentFragment = currentFragments.FirstOrDefault();

			switch (currentFragment)
			{
				case IlianthosHousesFragment _:
					return DroidPages.IlianthosHouses;
				case HeliosFragment _:
					return DroidPages.Helios;
				case AnthosFragment _:
					return DroidPages.Anthos;
				case FaethonFragment _:
					return DroidPages.Faethon;
				case ThingsToDoFragment _:
					return DroidPages.ThingsToDo;
				case EventsFragment _:
					return DroidPages.Events;
				case ThingsToDoMapFragment _:
					return DroidPages.Map;
				case InfoFragment _:
					return DroidPages.Info;
				case VerifyReservationFragment _:
					return DroidPages.VerifyReservation;
				case RequestedServicesFragment _:
					return DroidPages.RequestedServices;
				case RoomServicesFragment _:
					return DroidPages.RoomServices;
				case HotelServicesFragment _:
					return DroidPages.HotelServices;
				case VerifyPartnerFragment _:
					return DroidPages.VerifyPartner;
				case AdministrationFragment _:
					return DroidPages.Administration;
				default:
					return DroidPages.IlianthosHouses;
			}
		}

		public void UpdateMenuForPartner()
		{
			this.PartnerAdministrationMenuItem.SetVisible(HotelApplication.Instance.IsPartner);
		}

		private void DisposeSubscriptions()
		{

		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override async void OnResume()
		{
			await Init();
			base.OnResume();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			SaveCurrentSelectedPage();
			base.OnSaveInstanceState(outState);
		}

		private void SaveCurrentSelectedPage()
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			this.Intent?.PutExtras(existingExtras);
		}

		public override void OnTrimMemory([GeneratedEnum] TrimMemory level)
		{
			switch (level)
			{
				case TrimMemory.Moderate:
				case TrimMemory.RunningLow:
				case TrimMemory.RunningCritical:
					{
						//ReclaimMemory();
						break;
					}
			}
			base.OnTrimMemory(level);
		}

		private void PreLoadImages()
		{
			House heliosHouseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Helios.ToString());
			string heliosHouseModelFirstImage = heliosHouseModel?.Images.FirstOrDefault(i => i.EndsWith("_1"));

			House anthosHouseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Anthos.ToString());
			string anthosHouseModelFirstImage = anthosHouseModel?.Images.FirstOrDefault(i => i.EndsWith("_1"));

			House faethonHouseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Faethon.ToString());
			string faethonHouseModelFirstImage = faethonHouseModel?.Images.FirstOrDefault(i => i.EndsWith("_1"));

			if (heliosHouseModelFirstImage != null && !ServicesProvider.ImageKeysHolder.IsImageInCache(heliosHouseModelFirstImage, Enums.ImageType.Home.ToString()))
			{
				ThreadPool.QueueUserWorkItem(_ => PreLoadImage(heliosHouseModelFirstImage, Urls.GetHouseImageUrl(heliosHouseModelFirstImage, 100, UIHelper.GetResizeImageWidth(heliosHouseModelFirstImage), UIHelper.GetResizeImageHeight(heliosHouseModelFirstImage))));
			}
			if (anthosHouseModelFirstImage != null && !ServicesProvider.ImageKeysHolder.IsImageInCache(anthosHouseModelFirstImage, Enums.ImageType.Home.ToString()))
			{
				ThreadPool.QueueUserWorkItem(_ => PreLoadImage(anthosHouseModelFirstImage, Urls.GetHouseImageUrl(anthosHouseModelFirstImage, 100, UIHelper.GetResizeImageWidth(anthosHouseModelFirstImage), UIHelper.GetResizeImageHeight(anthosHouseModelFirstImage))));
			}
			if (faethonHouseModelFirstImage != null && !ServicesProvider.ImageKeysHolder.IsImageInCache(faethonHouseModelFirstImage, Enums.ImageType.Home.ToString()))
			{
				ThreadPool.QueueUserWorkItem(_ => PreLoadImage(faethonHouseModelFirstImage, Urls.GetHouseImageUrl(faethonHouseModelFirstImage, 100, UIHelper.GetResizeImageWidth(faethonHouseModelFirstImage), UIHelper.GetResizeImageHeight(faethonHouseModelFirstImage))));
			}
		}

		private void PreLoadImage(string imageKey, string imageUrl)
		{
			try
			{
				ImageService.Instance
					.LoadUrl(imageUrl)
					.Success(() =>
					{
						ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Home.ToString(), imageKey);
					})
					.CacheKey(imageKey)
					.Preload();
			}
			catch (System.Exception)
			{

			}
		}

		//private void ReclaimMemory()
		//{
		//	var displayedChild = MainViewFlipper.DisplayedChild;

		//	var imageChildren = new List<int> { (int)DroidPages.Helios, (int)DroidPages.Anthos, (int)DroidPages.Faethon, (int)DroidPages.Info, (int)DroidPages.HotelServices, (int)DroidPages.Notifications };
		//	var eligibleChildrenExceptDisplayed = imageChildren.Except(new List<int> { displayedChild });
		//	foreach (int childToClean in eligibleChildrenExceptDisplayed)
		//	{
		//		if (childToClean == (int)DroidPages.Helios)
		//		{
		//			var heliosFragment = HeliosFragment as BaseFragment;
		//			heliosFragment.RecycleCarousel();
		//			var houseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Helios.ToString());
		//			foreach (string imageName in houseModel?.Images ?? new List<string>())
		//			{
		//				if (!imageName.EndsWith("_1"))
		//				{
		//					Task.Run(async () =>
		//					{
		//						await ImageService.Instance.InvalidateCacheEntryAsync(imageName, CacheType.Memory, false);
		//					});
		//				}
		//			}
		//		}
		//		if (childToClean == (int)DroidPages.Anthos)
		//		{
		//			var heliosFragment = AnthosFragment as BaseFragment;
		//			heliosFragment.RecycleCarousel();
		//			var houseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Anthos.ToString());
		//			foreach (string imageName in houseModel?.Images ?? new List<string>())
		//			{
		//				if (!imageName.EndsWith("_1"))
		//				{
		//					Task.Run(async () =>
		//					{
		//						await ImageService.Instance.InvalidateCacheEntryAsync(imageName, CacheType.Memory, false);
		//					});
		//				}
		//			}
		//		}
		//		if (childToClean == (int)DroidPages.Faethon)
		//		{
		//			var heliosFragment = FaethonFragment as BaseFragment;
		//			heliosFragment.RecycleCarousel();
		//			var houseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Faethon.ToString());
		//			foreach (string imageName in houseModel?.Images ?? new List<string>())
		//			{
		//				if (!imageName.EndsWith("_1"))
		//				{
		//					Task.Run(async () =>
		//					{
		//						await ImageService.Instance.InvalidateCacheEntryAsync(imageName, CacheType.Memory, false);
		//					});
		//				}
		//			}
		//		}
		//		if (childToClean == (int)DroidPages.Info)
		//		{
		//			foreach (string imageName in ServicesProvider.ImageKeysHolder.GetImagesForType(Enums.ImageType.Info.ToString()))
		//			{
		//				Task.Run(async () =>
		//				{
		//					await ImageService.Instance.InvalidateCacheEntryAsync(imageName, CacheType.Memory, false);
		//				});
		//			}
		//		}
		//		if (childToClean == (int)DroidPages.Notifications)
		//		{
		//			foreach (string imageName in ServicesProvider.ImageKeysHolder.GetImagesForType(Enums.ImageType.Norifiacation.ToString()))
		//			{
		//				Task.Run(async () =>
		//				{
		//					await ImageService.Instance.InvalidateCacheEntryAsync(imageName, CacheType.Memory, false);
		//				});
		//			}
		//		}
		//	}
		//}
	}
}