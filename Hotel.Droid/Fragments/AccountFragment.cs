using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.Fragment.App;
using AndroidX.ViewPager.Widget;
using Hotel.Droid.Adapters;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Helpers;
using Xamarin.Essentials;
using Fragment = AndroidX.Fragment.App.Fragment;

namespace Hotel.Droid.Fragments
{
	public class AccountFragment : AbstractFragment
	{
		private Button verifyReservationButton;
		private Button requestedServicesButton;
		private LinearLayout accountButtonsLineraLayout;
		private ParallaxViewPager viewPager;
		private AccountPageChangeListener AccountPageListener;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_account, container, false);
		}

		public void Init()
		{
			this.verifyReservationButton = this.View.FindViewById<Button>(Resource.Id.fragment_account_verify_reservation_button);
			this.requestedServicesButton = this.View.FindViewById<Button>(Resource.Id.fragment_account_requested_services_button);
			this.accountButtonsLineraLayout = this.View.FindViewById<LinearLayout>(Resource.Id.fragment_account_linear_layout);

			this.viewPager = this.View.FindViewById<ParallaxViewPager>(Resource.Id.fragment_account_viewpager);

			if (this.verifyReservationButton == null || this.requestedServicesButton == null ||
				this.viewPager == null || this.accountButtonsLineraLayout == null)
				return;

			bool isRequestedServicesSelected = this.Activity.Intent?.GetBooleanExtra("accountIsRequestedServicesSelected", false) ?? false;

			if (isRequestedServicesSelected)
			{
				this.requestedServicesButton.Selected = true;
				this.verifyReservationButton.Selected = false;
			}
			else
			{
				this.requestedServicesButton.Selected = false;
				this.verifyReservationButton.Selected = true;
			}

			if (this.viewPager.Adapter == null)
			{
				List<Fragment> fragments = new List<Fragment>
				{
					new VerifyReservationFragment(),
					new RequestedServicesFragment()
				};

				this.viewPager.Adapter = new CustomPagerAdapter(this.ChildFragmentManager, fragments);
				this.AccountPageListener = new AccountPageChangeListener(this);
				this.viewPager.ClearOnPageChangeListeners();
				this.viewPager.AddOnPageChangeListener(this.AccountPageListener);
			}

			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{

		}

		public void SetMobileClientORPartnerUI(bool isPartner)
		{
			if (isPartner)
			{
				this.accountButtonsLineraLayout.Visibility = ViewStates.Gone;
			}
			else
			{
				this.accountButtonsLineraLayout.Visibility = ViewStates.Visible;
			}
		}

		private void BindSubscriptions()
		{
			verifyReservationButton.Click += VerifyReservationButton_Click;
			requestedServicesButton.Click += RequestedServicesButton_Click;
		}

		private void RequestedServicesButton_Click(object sender, EventArgs e)
		{
			this.verifyReservationButton.Selected = false;
			this.requestedServicesButton.Selected = true;
			SelectPageButtonClick();
		}

		private void VerifyReservationButton_Click(object sender, EventArgs e)
		{
			this.verifyReservationButton.Selected = true;
			this.requestedServicesButton.Selected = false;
			SelectPageButtonClick();
		}

		public void DisposeSubscriptions()
		{
			if (this.ChildFragmentManager.BackStackEntryCount > 0)
				this.ChildFragmentManager.PopBackStack();

			verifyReservationButton.Click -= VerifyReservationButton_Click;
			requestedServicesButton.Click -= RequestedServicesButton_Click;
		}

		private void SelectPageButtonClick()
		{
			if (this.viewPager.CurrentItem == (int)AccountPages.VerifyReservation)
			{
				this.viewPager.OverrideDuration(true);
				this.viewPager.SetCurrentItem(this.viewPager.CurrentItem + 1, true);
				this.viewPager.Adapter.NotifyDataSetChanged();
			}
			else if (this.viewPager.CurrentItem == (int)AccountPages.RequestedServices)
			{
				this.viewPager.OverrideDuration(true);
				this.viewPager.SetCurrentItem(this.viewPager.CurrentItem - 1, true);
                this.viewPager.Adapter.NotifyDataSetChanged();
            }
		}

		public void RefreshRequestedServices()
		{
			//Get the Requested Services Fragment and update!
			if ((this.viewPager.Adapter as CustomPagerAdapter)?.GetRegisteredFragment((int)AccountPages.RequestedServices) is RequestedServicesFragment requestedServicesFragment)
				requestedServicesFragment.InitFlow();
		}

		private void HandlePagerScroll()
		{
			int currentItem = this.viewPager.CurrentItem;
			if (currentItem == (int)AccountPages.VerifyReservation)
			{
				this.requestedServicesButton.Selected = false;
				this.verifyReservationButton.Selected = true;
			}
			else if (currentItem == (int)AccountPages.RequestedServices)
			{
				this.requestedServicesButton.Selected = true;
				this.verifyReservationButton.Selected = false;
			}
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Activity.Intent?.Extras ?? new Bundle();
			existingExtras.PutBoolean("accountIsRequestedServicesSelected", this.requestedServicesButton.Selected);
			this.Activity.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private class AccountPageChangeListener : Java.Lang.Object, ViewPager.IOnPageChangeListener
		{
			private WeakReference<AccountFragment> WeakAccountFragment { get; set; }

			public AccountPageChangeListener(AccountFragment accountFragment)
			{
				this.WeakAccountFragment = new WeakReference<AccountFragment>(accountFragment);
			}

			public void OnPageScrolled(int position, float positionOffset, int positionOffsetPixels)
			{

			}

			public void OnPageScrollStateChanged(int state)
			{
				if (state == ViewPager.ScrollStateIdle && this.WeakAccountFragment.TryGetTarget(out AccountFragment accountFragment))
				{
					accountFragment.HandlePagerScroll();
				}
			}

			public void OnPageSelected(int position)
			{

			}
		}
	}
}