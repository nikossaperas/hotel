using Android.OS;
using Android.Views;
using System.Collections.Generic;
using Android.Support.V4.View;
using Framework.Common;
using Google.Android.Material.FloatingActionButton;
using Hotel.Droid.Activities;
using Hotel.Droid.Adapters;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Helpers;

namespace Hotel.Droid.Fragments
{
    public class ThingsToDoFragment : Android.Support.V4.App.Fragment
    {
        private ParallaxViewPager ViewPager { get; set; }
        private FloatingActionButton Fab { get; set; }
        private PageChangeListener PageListener { get; set; }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.fragment_thingstodo, container, false);
        }

        public void Init()
        {
            if (this.Activity is MainActivity mainActivity)
            {
                if (mainActivity.GetCurrentPage() == DroidPages.ThingsToDo)
                {
                    this.ViewPager = this.View.FindViewById<ParallaxViewPager>(Resource.Id.main_fragment_viewpager);

                    var fragments = new List<Android.Support.V4.App.Fragment>
                    {
                        ThingsToDoItemFragment.GetNewInstance(Enums.ThingsToDo.Rizes.ToString()),
                        ThingsToDoItemFragment.GetNewInstance(Enums.ThingsToDo.Vioma.ToString()),
                        ThingsToDoItemFragment.GetNewInstance(Enums.ThingsToDo.HorseLand.ToString()),
                        ThingsToDoItemFragment.GetNewInstance(Enums.ThingsToDo.AroundMykonos.ToString())
                    };

                    this.Fab = this.View.FindViewById<FloatingActionButton>(Resource.Id.main_fragment_viewpager_next_fab);
                    this.Fab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });
                    this.Fab.SetOnClickListener(new NextPageClickListener(this.ViewPager, fragments.Count));

                    if (this.ViewPager.Adapter == null)
                    {
                        this.ViewPager.Adapter = new MainFragmentPagerAdapter(this.ChildFragmentManager, fragments);
                        this.PageListener = new PageChangeListener(this.ViewPager.Adapter as MainFragmentPagerAdapter, this.Fab, fragments.Count);
                        this.ViewPager.ClearOnPageChangeListeners();
                        this.ViewPager.AddOnPageChangeListener(this.PageListener);
                    }
                }
            }
        }

        public override void OnResume()
        {
            Init();
            base.OnResume();
        }

        public void DisposeSubscriptions()
        {
            this.Fab?.SetOnClickListener(null);

            if (this.PageListener != null)
            {
                this.ViewPager?.RemoveOnPageChangeListener(this.PageListener);
            }

            this.PageListener = null;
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
                var currentItem = this.ViewPager.CurrentItem;
                //If we are in the last item go to start
                if (currentItem == this.MaxItemsCount - 1)
                {
                    this.ViewPager.OverrideDuaration(true);
                    this.ViewPager.SetCurrentItem(0, false);
                }
                else
                {
                    var nextItem = currentItem + 1;
                    if (nextItem < this.MaxItemsCount)
                    {
                        this.ViewPager.OverrideDuaration(true);
                        this.ViewPager.SetCurrentItem(nextItem, true);
                    }
                }
            }
        }

        private class PageChangeListener : Java.Lang.Object, ViewPager.IOnPageChangeListener
        {
            private MainFragmentPagerAdapter Adapter { get; set; }
            private FloatingActionButton Fab { get; set; }
            private ParallaxViewPager ViewPager { get; set; }

            private int MaxItemsCount { get; set; }

            public PageChangeListener(MainFragmentPagerAdapter adapter, FloatingActionButton fab, int maxitemsCount)
            {
                this.Adapter = adapter;
                this.Fab = fab;
                this.MaxItemsCount = maxitemsCount;
            }

            public void OnPageScrolled(int position, float positionOffset, int positionOffsetPixels)
            {
                Android.Support.V4.App.Fragment currentFragment = this.Adapter.GetRegisteredFragment(position);
                View currentFragmentImageView = null;
                if (currentFragment != null)
                {
                    currentFragmentImageView = currentFragment.View.FindViewById<View>(Resource.Id.mainitem_imageView);
                    currentFragmentImageView.TranslationX = positionOffsetPixels / 2;
                }

                Android.Support.V4.App.Fragment nextFragment = this.Adapter.GetRegisteredFragment(position + 1);

                if (currentFragmentImageView != null && nextFragment != null)
                {
                    View nextFragmentImageView = nextFragment.View.FindViewById<View>(Resource.Id.mainitem_imageView);
                    nextFragmentImageView.TranslationX = (-(currentFragmentImageView.Width - positionOffsetPixels) / 2);
                }

                var currentItem = position;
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