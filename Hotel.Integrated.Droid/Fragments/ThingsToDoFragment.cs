using System.Collections.Generic;
using Android.OS;
using Android.Views;
using AndroidX.Fragment.App;
using AndroidX.ViewPager.Widget;
using Google.Android.Material.FloatingActionButton;
using Hotel.Integrated.Droid.Adapters;
using Hotel.Integrated.Droid.CustomViews;
using Hotel.Integrated.Droid.Helpers;
using Framework.Common;
using Resource = Hotel.Integrated.Droid.Resource;
using Fragment = AndroidX.Fragment.App.Fragment;

namespace Hotel.Integrated.Droid.Fragments
{
	public class ThingsToDoFragment : AbstractFragment
	{
		private ParallaxViewPager viewPager;
		private FloatingActionButton fab;
		private ThingsToDoPageChangeListener ThingsToDoPageListener;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_thingstodo, container, false);
		}

		public void Init()
		{
			this.viewPager = this.View.FindViewById<ParallaxViewPager>(Resource.Id.main_fragment_viewpager);
			this.fab = this.View.FindViewById<FloatingActionButton>(Resource.Id.main_fragment_viewpager_next_fab);

			if (this.viewPager == null || this.fab == null)
				return;

			List<Fragment> fragments = new List<Fragment>
			{
				ThingsToDoItemFragment.GetNewInstance(Enums.ThingsToDo.Rizes.ToString()),
				ThingsToDoItemFragment.GetNewInstance(Enums.ThingsToDo.Vioma.ToString()),
				ThingsToDoItemFragment.GetNewInstance(Enums.ThingsToDo.HorseLand.ToString()),
				ThingsToDoItemFragment.GetNewInstance(Enums.ThingsToDo.AroundMykonos.ToString())
			};

			this.fab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });
			this.fab.SetOnClickListener(new NextPageClickListener(this.viewPager, fragments.Count));
			this.viewPager.Adapter = new CustomPagerAdapter(this.ChildFragmentManager, fragments);

			this.ThingsToDoPageListener = new ThingsToDoPageChangeListener(this.viewPager.Adapter as CustomPagerAdapter, this.fab, fragments.Count);
			this.viewPager.ClearOnPageChangeListeners();
			this.viewPager.AddOnPageChangeListener(this.ThingsToDoPageListener);
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			this.fab?.SetOnClickListener(null);

			if (this.ThingsToDoPageListener != null)
				this.viewPager?.RemoveOnPageChangeListener(this.ThingsToDoPageListener);

			(this.viewPager?.Adapter as CustomPagerAdapter)?.DisposeSubscriptions();

			this.ThingsToDoPageListener = null;
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private class NextPageClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private ParallaxViewPager ViewPager { get; set; }

			private int MaxItemsCount { get; set; }

			public NextPageClickListener(ParallaxViewPager viewPager, int maxItemsCount)
			{
				this.ViewPager = viewPager;
				this.MaxItemsCount = maxItemsCount;
			}

			public void OnClick(View v)
			{
				int currentItem = this.ViewPager.CurrentItem;
				//If we are in the last item go to start
				if (currentItem == this.MaxItemsCount - 1)
				{
					this.ViewPager.OverrideDuration(true);
					this.ViewPager.SetCurrentItem(0, false);
				}
				else
				{
					int nextItem = currentItem + 1;
					if (nextItem < this.MaxItemsCount)
					{
						this.ViewPager.OverrideDuration(true);
						this.ViewPager.SetCurrentItem(nextItem, true);
					}
				}
			}
		}

		private class ThingsToDoPageChangeListener : Java.Lang.Object, ViewPager.IOnPageChangeListener
		{
			private CustomPagerAdapter Adapter { get; set; }
			private FloatingActionButton Fab { get; set; }
			private ParallaxViewPager ViewPager { get; set; }

			private int MaxItemsCount { get; set; }

			public ThingsToDoPageChangeListener(CustomPagerAdapter adapter, FloatingActionButton fab, int maxitemsCount)
			{
				this.Adapter = adapter;
				this.Fab = fab;
				this.MaxItemsCount = maxitemsCount;
			}

			public void OnPageScrolled(int position, float positionOffset, int positionOffsetPixels)
			{
				Fragment currentFragment = this.Adapter.GetRegisteredFragment(position);
				View currentFragmentImageView = null;
				if (currentFragment != null)
				{
					currentFragmentImageView = currentFragment.View.FindViewById<View>(Resource.Id.mainitem_imageView);
					currentFragmentImageView.TranslationX = positionOffsetPixels / 2;
				}

				Fragment nextFragment = this.Adapter.GetRegisteredFragment(position + 1);

				if (currentFragmentImageView != null && nextFragment != null)
				{
					View nextFragmentImageView = nextFragment.View.FindViewById<View>(Resource.Id.mainitem_imageView);
					nextFragmentImageView.TranslationX = (-(currentFragmentImageView.Width - positionOffsetPixels) / 2);
				}

				int currentItem = position;
				//If we are in before the last item show next
				if (currentItem < this.MaxItemsCount - 1)
				{
					this.Fab.SetImageResource(Resource.Drawable.next_fab);
				}
				else
				{
					this.Fab.SetImageResource(Resource.Drawable.prev_fab);
				}
			}

			public void OnPageScrollStateChanged(int state)
			{

			}

			public void OnPageSelected(int position)
			{

			}
		}
	}
}