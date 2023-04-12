using System;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using System.Collections.Generic;
using System.Linq;
using FFImageLoading;
using Android.Gms.Common;
using AndroidX.AppCompat.View.Menu;
using AndroidX.AppCompat.Widget;
using Framework.Common;
using Google.Android.Material.BottomNavigation;
using Microsoft.AppCenter.Analytics;
using Hotel.Droid.Fragments;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using PopupMenu = AndroidX.AppCompat.Widget.PopupMenu;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme.NoActionBar", ScreenOrientation = ScreenOrientation.Portrait)]
	public class MainActivity : AbstractActivity
	{
		private BottomNavigationView BottomNavigation;
		private PopupMenu PopupMenu;
		private bool isPartner;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_main);

			if (IsPlayServicesAvailable())
				CreateNotificationChannel();

			if (savedInstanceState == null)
				this.SupportFragmentManager.BeginTransaction().Replace(Resource.Id.fragment_container, new HomeFragment()).Commit();

			this.BottomNavigation = FindViewById<BottomNavigationView>(Resource.Id.bottom_navigation);
			if (this.BottomNavigation == null)
				return;

			this.isPartner = this.Intent?.GetBooleanExtra("isPartner", false) ?? false;

			if (this.isPartner)
			{
				//Show Account Fragment
				ShowPage(Resource.Id.nav_account);
				this.BottomNavigation.Visibility = ViewStates.Gone;
			}
			else
			{
				//Show Home
				ShowPage(Resource.Id.nav_home);
				this.BottomNavigation.Visibility = ViewStates.Visible;
			}
		}

		private void Init()
		{
			this.ParentView = FindViewById<View>(Resource.Id.fragment_container);
			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{
			 
		}

		private bool IsPlayServicesAvailable()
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
			if (GetCurrentPage() != (int)DroidPages.Home)
			{
				this.SupportFragmentManager.BeginTransaction().Replace(Resource.Id.fragment_container, new HomeFragment()).Commit();			 
				//ReclaimMemory();
			}
			else
			{
				base.OnBackPressed();
			}
		}

		private void ShowMykonosPopUpMenu()
		{
			View menuItem = FindViewById(Resource.Id.nav_mykonos);

			if (this.PopupMenu == null)
			{
				this.PopupMenu = new PopupMenu(this, menuItem);
				this.PopupMenu.Inflate(Resource.Menu.mykonos_menu_main);
				this.PopupMenu.SetOnMenuItemClickListener(new MykonosPopMenuItemClickListener(this));
			}
			MenuPopupHelper menuHelper = new MenuPopupHelper(this, (MenuBuilder)this.PopupMenu.Menu, menuItem);
			menuHelper.SetForceShowIcon(true);
			menuHelper.Show();
		}

		public void HandleMykonosMenuPopUpItemClickListener(int id)
		{
			ShowPage(id);
		}

		public BottomNavigationView GetBottomNamvigationView()
		{
			return this.BottomNavigation;
		}

		private void ShowPage(int id)
		{
			int newPage = GetCurrentDisplayPageFromLayoutId(id);

			if ((int)GetCurrentPage() == newPage)
				return;
			AndroidX.Fragment.App.FragmentTransaction fragmentTransaction;
			switch (newPage)
			{
				//https://stackoverflow.com/questions/23421701/how-to-apply-a-fade-in-fade-out-animation-when-replacing-a-fragment
				//https://stackoverflow.com/questions/3337513/what-are-the-actual-ms-time-values-for-androids-animtime-constants

				case (int)DroidPages.Home:
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.Replace(Resource.Id.fragment_container, new HomeFragment()).Commit();
					break;
				case (int)DroidPages.Account:
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.Replace(Resource.Id.fragment_container, new AccountFragment(), nameof(AccountFragment)).Commit();
					break;
				case (int)DroidPages.Mykonos:
					ShowMykonosPopUpMenu();
					break;
				case (int)DroidPages.ThingsToDo:
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.Replace(Resource.Id.fragment_container, new ThingsToDoFragment()).Commit();
					break;
				case (int)DroidPages.Events:
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.Replace(Resource.Id.fragment_container, new EventsFragment()).Commit();
					break;
				case (int)DroidPages.ThingsToMap:
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.Replace(Resource.Id.fragment_container, new ThingsToDoMapFragment()).Commit();
					break;
				case (int)DroidPages.Info:
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.Replace(Resource.Id.fragment_container, new InfoFragment()).Commit();
					break;
				case (int)DroidPages.Services:
					fragmentTransaction = this.SupportFragmentManager.BeginTransaction();
					fragmentTransaction.Replace(Resource.Id.fragment_container, new ServicesFragment()).Commit();
					break;
			} 
		}

		private int GetCurrentDisplayPageFromLayoutId(int layoutId)
		{
			switch (layoutId)
			{
				case Resource.Id.nav_home:
					return (int)DroidPages.Home;
				case Resource.Id.nav_services:
					return (int)DroidPages.Services;
				case Resource.Id.nav_account:
					return (int)DroidPages.Account;
				case Resource.Id.nav_mykonos:
					return (int)DroidPages.Mykonos;
				case Resource.Id.nav_thingstodo:
					return (int)DroidPages.ThingsToDo;
				case Resource.Id.nav_events:
					return (int)DroidPages.Events;
				case Resource.Id.nav_thingstodomap:
					return (int)DroidPages.ThingsToMap;
				case Resource.Id.nav_info:
					return (int)DroidPages.Info;
				default:
					return (int)DroidPages.Home;
			}
		}

		public DroidPages GetCurrentPage()
		{
			List<AndroidX.Fragment.App.Fragment> currentFragments = this.SupportFragmentManager.Fragments.Where(fragment => fragment != null && fragment.IsVisible && fragment is AbstractFragment).ToList();

			AndroidX.Fragment.App.Fragment currentFragment = currentFragments.FirstOrDefault();

			switch (currentFragment)
			{
				case HomeFragment _:
					return DroidPages.Home;
				case ServicesFragment _:
					return DroidPages.Services;
				case AccountFragment _:
					return DroidPages.Account;
				case ThingsToDoFragment _:
					return DroidPages.ThingsToDo;
				case EventsFragment _:
					return DroidPages.Events;
				case ThingsToDoMapFragment _:
					return DroidPages.ThingsToMap;
				case InfoFragment _:
					return DroidPages.Info;
				default:
					return DroidPages.Home;
			}
		}

		private void BindSubscriptions()
		{
			this.BottomNavigation.ItemSelected += BottomNavigation_ItemSelected;
		}

		private void BottomNavigation_ItemSelected(object sender, Google.Android.Material.Navigation.NavigationBarView.ItemSelectedEventArgs e)
		{
			ShowPage(e.Item.ItemId);
		}

		private void DisposeSubscriptions()
		{
			this.BottomNavigation.ItemSelected -= BottomNavigation_ItemSelected;
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutBoolean("isPartner",this.isPartner);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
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
			catch (Exception)
			{

			}
		}
		 
		public void SetMobileClientORPartnerUI(bool isPartner)
		{
			if(!UIHelper.IsActivityVisible(this))
				return;

			if (isPartner)			
				this.BottomNavigation.Visibility = ViewStates.Gone;			
			else			
				this.BottomNavigation.Visibility = ViewStates.Visible;			
		}

		private class MykonosPopMenuItemClickListener : Java.Lang.Object, PopupMenu.IOnMenuItemClickListener
		{
			private WeakReference<MainActivity> WeakMainActivity;
			public MykonosPopMenuItemClickListener(MainActivity mainActivity)
			{
				this.WeakMainActivity = new WeakReference<MainActivity>(mainActivity);
			}

			public bool OnMenuItemClick(IMenuItem item)
			{
				if (this.WeakMainActivity.TryGetTarget(out MainActivity activity))
				{
					activity.HandleMykonosMenuPopUpItemClickListener(item.ItemId);
				}

				return true;
			}
		}
	}
}