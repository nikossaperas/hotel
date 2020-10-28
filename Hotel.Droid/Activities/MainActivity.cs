using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Support.V4.View;
using Android.Support.V4.Widget;
using Android.Support.V7.App;
using Android.Views;
using Android.Widget;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Android.Runtime;
using Xamarin.Essentials;
using FFImageLoading;
using FFImageLoading.Cache;
using Android.Gms.Common;
using Framework.Common;
using Framework.Models;
using Google.Android.Material.Navigation;
using Microsoft.AppCenter.Analytics;
using Hotel.Droid.Fragments;
using Hotel.Droid.Helpers;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme.NoActionBar", ScreenOrientation = ScreenOrientation.Portrait)]
	public class MainActivity : AbstractActivity, NavigationView.IOnNavigationItemSelectedListener
	{
		private HeliosFragment HeliosFragment;
		private AnthosFragment AnthosFragment;
		private FaethonFragment FaethonFragment;
		private NotificationsFragment NotificationsFragment;
		private VerifyReservationFragment VerifyReservationFragment;
		private VerifyPartnerFragment VerifyPartnerFragment;
		private AdministrationFragment AdministrationFragment;
		private RequestedServicesFragment RequestedServicesFragment;
		private InfoFragment InfoFragment;
		private ThingsToDoFragment ThingsToDoFragment;
		private ThingsToDoMapFragment ThingsToDoMapFragment;
		private HotelServicesFragment HotelServicesFragment;
		private RoomServicesFragment RoomServicesFragment;

		public List<House> HousesModel;
		private ViewFlipper MainViewFlipper;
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
		}

		private async Task InitModel()
		{
			var jsonModel = this.Intent.GetStringExtra("housesModel");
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

			var toolbar = FindViewById<Android.Support.V7.Widget.Toolbar>(Resource.Id.toolbar);
			SetSupportActionBar(toolbar);

			var drawer = FindViewById<DrawerLayout>(Resource.Id.drawer_layout);

			if (this.DrawerListener != null)
			{
				drawer.RemoveDrawerListener(this.DrawerListener);
			}
			this.DrawerListener = new ActionBarDrawerToggle(this, drawer, toolbar, Resource.String.navigation_drawer_open, Resource.String.navigation_drawer_close);
			drawer.AddDrawerListener(this.DrawerListener);
			this.DrawerListener.SyncState();

			var navigationView = FindViewById<NavigationView>(Resource.Id.nav_view);

			//Making the Group Titles Bold
			var ilianthosHousesGroupTitle = navigationView.Menu.FindItem(Resource.Id.nav_group_title_ilianthos_houses);
			ilianthosHousesGroupTitle.SetTitle(UIHelper.GetBoldString(ilianthosHousesGroupTitle.TitleFormatted.ToArray()));

			var thingsToDoGroupTitle = navigationView.Menu.FindItem(Resource.Id.nav_group_title_things_to_do);
			thingsToDoGroupTitle.SetTitle(UIHelper.GetBoldString(thingsToDoGroupTitle.TitleFormatted.ToArray()));

			var reservationsDoGroupTitle = navigationView.Menu.FindItem(Resource.Id.nav_group_title_reservations);
			reservationsDoGroupTitle.SetTitle(UIHelper.GetBoldString(reservationsDoGroupTitle.TitleFormatted.ToArray()));

			var servicesGroupTitle = navigationView.Menu.FindItem(Resource.Id.nav_group_title_services);
			servicesGroupTitle.SetTitle(UIHelper.GetBoldString(servicesGroupTitle.TitleFormatted.ToArray()));

			navigationView.SetNavigationItemSelectedListener(this);

			this.HeliosFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_helios) as HeliosFragment;
			this.AnthosFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_anthos) as AnthosFragment;
			this.FaethonFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_faethon) as FaethonFragment;
			this.NotificationsFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_notifications) as NotificationsFragment;
			this.RoomServicesFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.room_services_fragment) as RoomServicesFragment;
			this.VerifyReservationFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.verify_reservation_fragment) as VerifyReservationFragment;
			this.AdministrationFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.administration_fragment) as AdministrationFragment;
			this.VerifyPartnerFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.partners_fragment) as VerifyPartnerFragment;
			this.RequestedServicesFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.requested_services_fragment) as RequestedServicesFragment;
			this.InfoFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_info) as InfoFragment;
			this.ThingsToDoFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_thingstodo) as ThingsToDoFragment;
			this.ThingsToDoMapFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_thingstodomap) as ThingsToDoMapFragment;
			this.HotelServicesFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.hotel_services_fragment) as HotelServicesFragment;

			this.MainViewFlipper = FindViewById<ViewFlipper>(Resource.Id.main_view_flipper);
			var displayedChild = this.Intent.GetIntExtra("DisplayedChild", (int)DroidPages.IlianthosHouses);
			this.MainViewFlipper.DisplayedChild = displayedChild;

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

			var channelName = "NotificationsChannel";
			var channelDescription = string.Empty;
			var channel = new NotificationChannel("NotificationsChannel", channelName, NotificationImportance.Default)
			{
				Description = channelDescription
			};

			var notificationManager = (NotificationManager)GetSystemService(NotificationService);
			notificationManager.CreateNotificationChannel(channel);
		}

		public override void OnBackPressed()
		{
			DrawerLayout drawer = FindViewById<DrawerLayout>(Resource.Id.drawer_layout);
			if (drawer.IsDrawerOpen(GravityCompat.Start))
			{
				drawer.CloseDrawer(GravityCompat.Start);
			}
			else
			{
				if (MainViewFlipper.DisplayedChild != (int)DroidPages.IlianthosHouses)
				{

					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.IlianthosHouses));
					MainViewFlipper.DisplayedChild = (int)DroidPages.IlianthosHouses;
					SaveCurrentSelectedPage();

					DisposeAllSubscriptions();
					ReclaimMemory();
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
			drawer.CloseDrawer(GravityCompat.Start);
			return true;
		}

		private void ShowPage(int id, bool fromNotification = false)
		{
			var newPage = GetCurrentDisplayPageFromLayoutId(id);

			if ((int)GetCurrentPage() == newPage)
				return;

			switch (newPage)
			{
				case (int)DroidPages.IlianthosHouses:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.IlianthosHouses));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.IlianthosHouses;
					break;
				case (int)DroidPages.Helios:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Helios));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.Helios;
					HeliosFragment.Init();
					break;
				case (int)DroidPages.Anthos:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Anthos));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.Anthos;
					AnthosFragment.Init();
					break;
				case (int)DroidPages.Faethon:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Faethon));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.Faethon;
					FaethonFragment.Init();
					break;
				case (int)DroidPages.ThingsToDo:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.ThingsToDo));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.ThingsToDo;
					ThingsToDoFragment.Init();
					break;
				case (int)DroidPages.Notifications:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Notifications));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.Notifications;
					NotificationsFragment.Init();
					break;
				case (int)DroidPages.Map:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Map));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.Map;
					ThingsToDoMapFragment.Init();
					break;
				case (int)DroidPages.Info:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Info));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.Info;
					InfoFragment.Init();
					break;
				case (int)DroidPages.VerifyReservation:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.VerifyReservation));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.VerifyReservation;
					VerifyReservationFragment.Init(reset: true);
					break;
				case (int)DroidPages.RequestedServices:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.RequestedServices));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.RequestedServices;
					RequestedServicesFragment.Init();
					break;
				case (int)DroidPages.RoomServices:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.RoomServices));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.RoomServices;
					RoomServicesFragment.Init();
					break;
				case (int)DroidPages.HotelServices:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.HotelServices));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.HotelServices;
					HotelServicesFragment.Init();
					break;
				case (int)DroidPages.VerifyPartner:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.VerifyPartner));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.VerifyPartner;
					VerifyPartnerFragment.Init(reset: true);
					break;
				case (int)DroidPages.Administration:
					SetToolBarTitle(DroidUtils.GetPageTitle(DroidPages.Administration));
					this.MainViewFlipper.DisplayedChild = (int)DroidPages.Administration;
					AdministrationFragment.Init(goToMonitorPage: fromNotification);
					break;
			}

			DisposeAllSubscriptions();
			ReclaimMemory();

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
					return (int)DroidPages.Notifications;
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
			PartnerAdministrationMenuItem.SetVisible(false);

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
						var settingsActivityIntent = new Intent(Application.Context, typeof(SettingsActivity));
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
			return (DroidPages)MainViewFlipper.DisplayedChild;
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
			var existingExtras = this.Intent.Extras ?? new Bundle();
			existingExtras.PutInt("DisplayedChild", this.MainViewFlipper.DisplayedChild);
			this.Intent.PutExtras(existingExtras);
		}

		public override void OnTrimMemory([GeneratedEnum] TrimMemory level)
		{
			switch (level)
			{
				case TrimMemory.Moderate:
				case TrimMemory.RunningLow:
				case TrimMemory.RunningCritical:
					{
						ReclaimMemory();
						break;
					}
			}
			base.OnTrimMemory(level);
		}

		private void PreLoadImages()
		{
			var heliosHouseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Helios.ToString());
			var heliosHouseModelFirstImage = heliosHouseModel?.Images.FirstOrDefault(i => i.EndsWith("_1"));

			var anthosHouseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Anthos.ToString());
			var anthosHouseModelFirstImage = anthosHouseModel?.Images.FirstOrDefault(i => i.EndsWith("_1"));

			var faethonHouseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Faethon.ToString());
			var faethonHouseModelFirstImage = faethonHouseModel?.Images.FirstOrDefault(i => i.EndsWith("_1"));

			if (heliosHouseModelFirstImage != null && !ServicesProvider.ImageKeysHolder.IsImageInCache(heliosHouseModelFirstImage, Enums.ImageType.Home.ToString()))
			{
				ThreadPool.QueueUserWorkItem(_ => PreLoadImage(heliosHouseModelFirstImage, UIHelper.GetHouseImageUrl(heliosHouseModelFirstImage, 100, UIHelper.GetResizeImageWidth(heliosHouseModelFirstImage), UIHelper.GetResizeImageHeight(heliosHouseModelFirstImage))));
			}
			if (anthosHouseModelFirstImage != null && !ServicesProvider.ImageKeysHolder.IsImageInCache(anthosHouseModelFirstImage, Enums.ImageType.Home.ToString()))
			{
				ThreadPool.QueueUserWorkItem(_ => PreLoadImage(anthosHouseModelFirstImage, UIHelper.GetHouseImageUrl(anthosHouseModelFirstImage, 100, UIHelper.GetResizeImageWidth(anthosHouseModelFirstImage), UIHelper.GetResizeImageHeight(anthosHouseModelFirstImage))));
			}
			if (faethonHouseModelFirstImage != null && !ServicesProvider.ImageKeysHolder.IsImageInCache(faethonHouseModelFirstImage, Enums.ImageType.Home.ToString()))
			{
				ThreadPool.QueueUserWorkItem(_ => PreLoadImage(faethonHouseModelFirstImage, UIHelper.GetHouseImageUrl(faethonHouseModelFirstImage, 100, UIHelper.GetResizeImageWidth(faethonHouseModelFirstImage), UIHelper.GetResizeImageHeight(faethonHouseModelFirstImage))));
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

		private void DisposeAllSubscriptions()
		{
			//Dispose all non visible fragment subscriptions
			if (this.GetCurrentPage() != DroidPages.RoomServices)
			{
				RoomServicesFragment.DisposeSubscriptions();
			}

			if (this.GetCurrentPage() != DroidPages.VerifyReservation)
			{
				VerifyReservationFragment.DisposeSubscriptions();
			}

			if (this.GetCurrentPage() != DroidPages.VerifyPartner)
			{
				VerifyPartnerFragment.DisposeSubscriptions();
			}

			if (this.GetCurrentPage() != DroidPages.Administration)
			{
				AdministrationFragment.DisposeSubscriptions();
			}

			if (this.GetCurrentPage() != DroidPages.RequestedServices)
			{
				RequestedServicesFragment.DisposeSubscriptions();
			}

			if (this.GetCurrentPage() != DroidPages.Info)
			{
				InfoFragment.DisposeSubscriptions();
			}

			if (this.GetCurrentPage() != DroidPages.ThingsToDo)
			{
				ThingsToDoFragment.DisposeSubscriptions();
			}

			if (this.GetCurrentPage() != DroidPages.HotelServices)
			{
				HotelServicesFragment.DisposeSubscriptions();
			}

			if (this.GetCurrentPage() != DroidPages.RoomServices)
			{
				RoomServicesFragment.DisposeSubscriptions();
			}

			if (this.GetCurrentPage() != DroidPages.Notifications)
			{
				NotificationsFragment.DisposeSubscriptions();
			}
		}

		private void ReclaimMemory()
		{
			var displayedChild = MainViewFlipper.DisplayedChild;

			var imageChildren = new List<int> { (int)DroidPages.Helios, (int)DroidPages.Anthos, (int)DroidPages.Faethon, (int)DroidPages.Info, (int)DroidPages.HotelServices, (int)DroidPages.Notifications };
			var eligibleChildrenExceptDisplayed = imageChildren.Except(new List<int> { displayedChild });
			foreach (int childToClean in eligibleChildrenExceptDisplayed)
			{
				if (childToClean == (int)DroidPages.Helios)
				{
					var heliosFragment = HeliosFragment as BaseFragment;
					heliosFragment.RecycleCarousel();
					var houseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Helios.ToString());
					foreach (string imageName in houseModel?.Images ?? new List<string>())
					{
						if (!imageName.EndsWith("_1"))
						{
							Task.Run(async () =>
							{
								await ImageService.Instance.InvalidateCacheEntryAsync(imageName, CacheType.Memory, false);
							});
						}
					}
				}
				if (childToClean == (int)DroidPages.Anthos)
				{
					var heliosFragment = AnthosFragment as BaseFragment;
					heliosFragment.RecycleCarousel();
					var houseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Anthos.ToString());
					foreach (string imageName in houseModel?.Images ?? new List<string>())
					{
						if (!imageName.EndsWith("_1"))
						{
							Task.Run(async () =>
							{
								await ImageService.Instance.InvalidateCacheEntryAsync(imageName, CacheType.Memory, false);
							});
						}
					}
				}
				if (childToClean == (int)DroidPages.Faethon)
				{
					var heliosFragment = FaethonFragment as BaseFragment;
					heliosFragment.RecycleCarousel();
					var houseModel = this.HousesModel?.FirstOrDefault(h => h.Name == DroidPages.Faethon.ToString());
					foreach (string imageName in houseModel?.Images ?? new List<string>())
					{
						if (!imageName.EndsWith("_1"))
						{
							Task.Run(async () =>
							{
								await ImageService.Instance.InvalidateCacheEntryAsync(imageName, CacheType.Memory, false);
							});
						}
					}
				}
				if (childToClean == (int)DroidPages.Info)
				{
					foreach (string imageName in ServicesProvider.ImageKeysHolder.GetImagesForType(Enums.ImageType.Info.ToString()))
					{
						Task.Run(async () =>
						{
							await ImageService.Instance.InvalidateCacheEntryAsync(imageName, CacheType.Memory, false);
						});
					}
				}
				if (childToClean == (int)DroidPages.Notifications)
				{
					foreach (string imageName in ServicesProvider.ImageKeysHolder.GetImagesForType(Enums.ImageType.Norifiacation.ToString()))
					{
						Task.Run(async () =>
						{
							await ImageService.Instance.InvalidateCacheEntryAsync(imageName, CacheType.Memory, false);
						});
					}
				}
			}
		}
	}
}