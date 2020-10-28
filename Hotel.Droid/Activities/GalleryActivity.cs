using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Newtonsoft.Json;
using System;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;

namespace Hotel.Droid.Activities
{
    [Activity(WindowSoftInputMode = SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class GalleryActivity : AbstractActivity
    {
        private House House;
        private int GalleryPosition;
        private RecyclerView GalleryRecycler { get; set; }
        private ProgressBar GalleryProgressBar { get; set; }

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_carousel);


            if (this.SupportActionBar != null)
            {
                this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
                this.SupportActionBar.SetDisplayShowHomeEnabled(true);

                this.SupportActionBar.SetDisplayShowCustomEnabled(true);
                this.SupportActionBar.SetDisplayShowTitleEnabled(false);

                var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
                this.SupportActionBar.CustomView = titleBarView;
            }
        }

        private void Init()
        {
            if (this.Intent.GetStringExtra("houseModel") != null)
            {
                this.House = JsonConvert.DeserializeObject<House>(this.Intent.GetStringExtra("houseModel"));
            }
            else
            {
                Finish();
            }

            this.GalleryPosition = this.Intent.GetIntExtra("galleryPosition", default(int));

            if (this.SupportActionBar != null)
                this.SupportActionBar.CustomView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).TextFormatted = UIHelper.GetSpannableWithFontForString(this, DroidUtils.GetHouseName(this.House.Name));

            SetUpGallery();
        }

        private void SetUpGallery()
        {
            this.GalleryRecycler = FindViewById<RecyclerView>(Resource.Id.gallery_carousel_recyclerView);
            this.GalleryProgressBar = FindViewById<ProgressBar>(Resource.Id.gallery_carousel_progressbar);
            this.GalleryRecycler.Visibility = ViewStates.Invisible;
            this.GalleryProgressBar.Visibility = ViewStates.Visible;
            this.GalleryRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Horizontal, false));
            if (this.GalleryRecycler.GetAdapter()==null)
            {
                this.GalleryRecycler.SetAdapter(new GalleryAdapter(this.House.Images));
            }
            this.GalleryRecycler.ClearOnScrollListeners();
            this.GalleryRecycler.AddOnScrollListener(new GalleryRecyclerScrollListener(this));

            if (this.GalleryRecycler.GetOnFlingListener() == null)
            {
                new PagerSnapHelper().AttachToRecyclerView(this.GalleryRecycler);
            }

            if (this.GalleryPosition != 0)
            {
                this.GalleryRecycler.GetLayoutManager().SmoothScrollToPosition(this.GalleryRecycler, new RecyclerView.State(), this.GalleryPosition);
            }
            else
            {
                this.GalleryRecycler.Visibility = ViewStates.Visible;
                this.GalleryProgressBar.Visibility = ViewStates.Gone;
            }
        }

        public void CarouselFinishedScrolling()
        {
            if (this.GalleryRecycler.GetLayoutManager() is LinearLayoutManager layoutManager)
            {
                this.GalleryPosition = layoutManager.FindFirstVisibleItemPosition();
            }

            Action handleFinishedScrolling = () =>
                {
                    this.GalleryRecycler.Visibility = ViewStates.Visible;
                    this.GalleryProgressBar.Visibility = ViewStates.Gone;
                };

            var handler = new Handler();
            handler.PostDelayed(handleFinishedScrolling, 1000);
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            var existingExtras = this.Intent.Extras ?? new Bundle();
            existingExtras.PutString("houseModel", JsonConvert.SerializeObject(this.House));
            existingExtras.PutInt("galleryPosition", this.GalleryPosition);
            this.Intent.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        protected override void OnStop()
        {
            this.GalleryRecycler?.ClearOnScrollListeners();
            this.GalleryRecycler?.SetLayoutManager(null);
            this.GalleryRecycler?.SetAdapter(null);
            base.OnStop();
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            if (item.ItemId == Android.Resource.Id.Home)
            {
                OnBackPressed();
                return true;
            }
            else
            {
                return base.OnOptionsItemSelected(item);
            }
        }

        private class GalleryRecyclerScrollListener : RecyclerView.OnScrollListener
        {
            private WeakReference<GalleryActivity> galleryActitvity;
            public GalleryRecyclerScrollListener(GalleryActivity activity)
            {
                this.galleryActitvity = new WeakReference<GalleryActivity>(activity);
            }

            public override void OnScrollStateChanged(RecyclerView recyclerView, int newState)
            {
                base.OnScrollStateChanged(recyclerView, newState);
                switch (newState)
                {
                    case RecyclerView.ScrollStateDragging:
                        //ImageService.Instance.SetPauseWork(true);
                        break;
                    case RecyclerView.ScrollStateIdle:
                        {
                            //ImageService.Instance.SetPauseWork(false);
                            this.galleryActitvity.TryGetTarget(out var activity);
                            activity?.CarouselFinishedScrolling();
                            break;
                        }
                }
            }
        }
    }
}