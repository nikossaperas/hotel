using Android.OS;
using Android.Views;
using System;
using System.Linq;
using System.Collections.Generic;
using Android.Content;
using Android.App;
using Newtonsoft.Json;
using Android.Widget;
using System.Reactive.Linq;
using AndroidX.AppCompat.Widget;
using AndroidX.RecyclerView.Widget;
using Hotel.Droid.Helpers;
using Framework.Common;
using Framework.Models;
using Hotel.Droid.Adapters;
using Hotel.Droid.Listeners;
using Hotel.Droid.Services;

namespace Hotel.Droid.Activities
{
    public abstract class HouseBaseActivity : AbstractActivity
    {
        private RecyclerView carouselRecycler;
        private AppCompatImageView previousImageView;
        private AppCompatImageView nextImageView;
        private TextView generalDescriptionTextView;
        private TextView generalDescriptionMoreTextView;
        private TextView amenitiesMoreTextView;
        internal House HouseModel;

        public abstract int GetLayoutResourceId();

        public abstract Enums.RoomTypes GetPage();

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(GetLayoutResourceId());

            if (this.SupportActionBar == null)
                return;

            this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
            this.SupportActionBar.SetDisplayShowHomeEnabled(true);

            this.SupportActionBar.SetDisplayShowCustomEnabled(true);
            this.SupportActionBar.SetDisplayShowTitleEnabled(false);

            View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
            TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);

            if (titleBarView == null || titleBarTextView == null)
                return;

            titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, Constants.HotelName);
            this.SupportActionBar.CustomView = titleBarView;
        }

        public void Init()
        {
            string hotelConfigurationModelJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());

            if (string.IsNullOrEmpty(hotelConfigurationModelJson))
                Finish();

            HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationModelJson);

            HouseModel = hotelConfiguration.RoomTypesConfiguration.FirstOrDefault(house => house.Name == GetPage().ToString());

            if (HouseModel == null)
                Finish();

            if (HouseModel.Images == null)
            {
                HouseModel.Images = new List<string>();
            }

            if (HouseModel.Ammentities == null)
            {
                HouseModel.Ammentities = new Ammentities { Groups = new List<Group>() };
            }

            if (HouseModel.SleepigArrangments == null)
            {
                HouseModel.SleepigArrangments = new Ammentities { Groups = new List<Group>() };
            }

            //Set the Carousel
            this.carouselRecycler = this.FindViewById<RecyclerView>(Resource.Id.main_carousel_recyclerView);
            this.previousImageView = this.FindViewById<AppCompatImageView>(Resource.Id.carousel_imageView_previous);
            this.nextImageView = this.FindViewById<AppCompatImageView>(Resource.Id.carousel_imageView_next);
            this.generalDescriptionTextView = this.FindViewById<TextView>(Resource.Id.general_description_textview);
            this.generalDescriptionMoreTextView = this.FindViewById<TextView>(Resource.Id.general_description_more_textview);

            if (this.carouselRecycler == null || this.previousImageView == null ||
                this.nextImageView == null || this.generalDescriptionTextView == null ||
                this.generalDescriptionMoreTextView == null)
                return;

            if (this.carouselRecycler.GetLayoutManager() == null)
                this.carouselRecycler.SetLayoutManager(new CenterZoomLayoutManager(this, LinearLayoutManager.Horizontal, false));

            this.carouselRecycler.GetRecycledViewPool().SetMaxRecycledViews(Resource.Layout.holder_carousel, this.HouseModel.Images.Count);

            this.carouselRecycler.SetAdapter(new CarouselAdapter(HouseModel.Images, new CarouselItemClickListener(carouselRecycler, this, JsonConvert.SerializeObject(this.HouseModel))));

            this.carouselRecycler.ClearOnScrollListeners();
            this.carouselRecycler.AddOnScrollListener(new CarouselScrollListener());

            if (this.carouselRecycler.GetOnFlingListener() == null)
            {
                new PagerSnapHelper().AttachToRecyclerView(carouselRecycler);
            }

            if (carouselRecycler.GetAdapter() == null)
            {
                carouselRecycler.SetAdapter(new CarouselAdapter(HouseModel.Images, new CarouselItemClickListener(carouselRecycler, this, JsonConvert.SerializeObject(this.HouseModel))));
                this.carouselRecycler.GetAdapter().NotifyDataSetChanged();
            }

            this.carouselRecycler.GetLayoutManager().SmoothScrollToPosition(carouselRecycler, new RecyclerView.State(), 0);

            if (HouseModel.Images.Count() == 1)
            {
                this.previousImageView.Visibility = ViewStates.Gone;
                this.nextImageView.Visibility = ViewStates.Gone;
            }
            else
            {
                this.previousImageView.SetOnClickListener(new CarouselPreviousNextClickListener(carouselRecycler));
                this.nextImageView.SetOnClickListener(new CarouselPreviousNextClickListener(carouselRecycler));

                this.previousImageView.Visibility = ViewStates.Visible;
                this.nextImageView.Visibility = ViewStates.Visible;
            }

            //Set the General Description Text
            if (generalDescriptionTextView != null)
                generalDescriptionTextView.TextFormatted = DroidUtils.FromHtml(HouseModel.GeneralDescription);

            if (generalDescriptionMoreTextView != null)
                generalDescriptionMoreTextView.Click += GeneralDescriptionMoreTextView_Click;

            //Set the Amenities
            IEnumerable<Section> amenitiesOnDisplay = HouseModel.Ammentities.Groups.SelectMany(g => g.Sections.Where(s => s.OnDisplay)).ToList();
            int totalAmenitiesOnDisplay = amenitiesOnDisplay.Count();
            int column1Count = (int)Math.Ceiling((decimal)(totalAmenitiesOnDisplay / 2.0));
            int column2Count = totalAmenitiesOnDisplay - column1Count;

            IEnumerable<Section> column1Amenities = amenitiesOnDisplay.Take(column1Count);
            IEnumerable<Section> column2Amenities = amenitiesOnDisplay.Skip(column1Count).Take(column2Count);

            TextView amenitiesColumn1TextView = this.FindViewById<TextView>(Resource.Id.amentities_column1_textview);
            if (amenitiesColumn1TextView != null)
            {
                string amenityTemplate = " &#8226; {0}";
                List<string> displayTexts = new List<string>();

                foreach (Section column1Amenity in column1Amenities)
                {
                    string displayText = String.IsNullOrEmpty(column1Amenity.Title)
                        ? column1Amenity.Text
                        : column1Amenity.Title;
                    displayTexts.Add(string.Format(amenityTemplate, displayText));
                }

                amenitiesColumn1TextView.TextFormatted = DroidUtils.FromHtml(string.Join("<br/>", displayTexts.ToArray()));
            }

            TextView amenitiesColumn2TextView = this.FindViewById<TextView>(Resource.Id.amentities_column2_textview);
            if (amenitiesColumn2TextView != null)
            {
                string amenityTemplate = " &#8226; {0}";
                List<string> displayTexts = new List<string>();

                foreach (Section column2Amenity in column2Amenities)
                {
                    string displayText = string.IsNullOrEmpty(column2Amenity.Title)
                        ? column2Amenity.Text
                        : column2Amenity.Title;
                    displayTexts.Add(string.Format(amenityTemplate, displayText));
                }

                amenitiesColumn2TextView.TextFormatted = DroidUtils.FromHtml(string.Join("<br/>", displayTexts.ToArray()));
            }

            this.amenitiesMoreTextView = this.FindViewById<TextView>(Resource.Id.amentities_more_textview);
            if (this.amenitiesMoreTextView != null)
                this.amenitiesMoreTextView.Click += AmenitiesMoreTextView_Click;

            //Set the Sleeping Arrangements
            RecyclerView sleepingRecyclerView = this.FindViewById<RecyclerView>(Resource.Id.sleeping_arrangements_recyclerView);
            if (sleepingRecyclerView != null)
            {
                sleepingRecyclerView.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));
                sleepingRecyclerView.SetAdapter(new SleepingArrangementsAdapter(JsonConvert.SerializeObject(this.HouseModel)));
            }
        }

        private void AmenitiesMoreTextView_Click(object sender, EventArgs e)
        {
            Intent generalActivityIntent = new Intent(Application.Context, typeof(RoomAmenitiesActivity));
            generalActivityIntent.PutExtra("houseModel", JsonConvert.SerializeObject(this.HouseModel));
            this.StartActivity(generalActivityIntent);
        }

        private void GeneralDescriptionMoreTextView_Click(object sender, EventArgs e)
        {
            Intent generalActivityIntent = new Intent(Application.Context, typeof(GeneralDescriptionActivity));
            generalActivityIntent.PutExtra("houseModel", JsonConvert.SerializeObject(HouseModel));
            this.StartActivity(generalActivityIntent);
        }

        public void DisposeSubscriptions()
        {
            this.generalDescriptionMoreTextView.Click -= GeneralDescriptionMoreTextView_Click;
            this.amenitiesMoreTextView.Click -= AmenitiesMoreTextView_Click;

            this.carouselRecycler?.GetAdapter()?.Dispose();
            this.carouselRecycler?.SetAdapter(null);
            this.carouselRecycler?.ClearOnScrollListeners();

            this.previousImageView?.SetOnClickListener(null);
            this.nextImageView?.SetOnClickListener(null);
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        private class CarouselPreviousNextClickListener : Java.Lang.Object, View.IOnClickListener
        {
            private WeakReference<RecyclerView> carouselRecycler;

            public CarouselPreviousNextClickListener(RecyclerView recycler)
            {
                this.carouselRecycler = new WeakReference<RecyclerView>(recycler);
            }

            public void OnClick(View v)
            {
                this.carouselRecycler.TryGetTarget(out RecyclerView recycler);

                if (recycler != null)
                {
                    int currentPosition = (recycler.GetLayoutManager() as LinearLayoutManager)?.FindFirstCompletelyVisibleItemPosition() ?? default(int);

                    int newPosition = default(int);
                    switch (v.Id)
                    {
                        case Resource.Id.carousel_imageView_next:
                            {
                                newPosition = currentPosition + 1;
                                break;
                            }
                        case Resource.Id.carousel_imageView_previous:
                            {
                                newPosition = currentPosition - 1;
                                break;
                            }
                    }

                    if (newPosition >= 0 && newPosition < recycler.GetAdapter().ItemCount)
                    {
                        recycler.GetLayoutManager().SmoothScrollToPosition(recycler, new RecyclerView.State(), newPosition);
                    }
                }
            }
        }

        private class CarouselScrollListener : RecyclerView.OnScrollListener
        {
            public CarouselScrollListener()
            {

            }

            public override void OnScrollStateChanged(RecyclerView recyclerView, int newState)
            {
                base.OnScrollStateChanged(recyclerView, newState);
                switch (newState)
                {
                    case RecyclerView.ScrollStateIdle:
                        //ImageService.Instance.SetPauseWork(false);
                        break;
                    case RecyclerView.ScrollStateDragging:
                        //ImageService.Instance.SetPauseWork(true);
                        break;
                    case RecyclerView.ScrollStateSettling:
                        break;
                }
            }
        }
    }
}