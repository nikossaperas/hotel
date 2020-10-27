using Android.OS;
using Android.Views;
using Android.Support.V7.Widget;
using System;
using System.Linq;
using System.Collections.Generic;
using Android.Support.V4.App;
using Android.Content;
using Android.App;
using Newtonsoft.Json;
using Android.Widget;
using System.Reactive.Linq;
using System.Threading;
using System.Reactive.Concurrency;
using AndroidX.RecyclerView.Widget;
using Hotel.Droid.Activities;
using Hotel.Droid.Helpers;
using Framework.Common;
using Framework.Models;
using Hotel.Droid.Adapters;

namespace Hotel.Droid.Fragments
{
    public abstract class BaseFragment : Android.Support.V4.App.Fragment
    {
        private RecyclerView CarouselRecycler;
        private IDisposable GeneralDescriptionMoreClickObservable;
        private IDisposable AmenitiesDescriptionMoreClickObservable;
        private AppCompatImageView PreviousImageView;
        private AppCompatImageView NextImageView;

        internal House HouseModel;

        public abstract int getLayoutResourceId();

        public abstract DroidPages getPage();

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(getLayoutResourceId(), container, false);
        }

        public void Init()
        {
            if (this.Activity is MainActivity mainActivity)
            {
                if (mainActivity.GetCurrentPage() == this.getPage())
                {
                    HouseModel = mainActivity.HousesModel?.FirstOrDefault(h => h.Name == getPage().ToString()) ?? new House();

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
                    this.CarouselRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.main_carousel_recyclerView);

                    this.CarouselRecycler.SetLayoutManager(new CenterZoomLayoutManager(this.Activity, LinearLayoutManager.Horizontal, false));
                    this.CarouselRecycler.GetRecycledViewPool().SetMaxRecycledViews(Resource.Layout.holder_carousel, this.HouseModel.Images.Count);

                    this.CarouselRecycler.SetAdapter(new CarouselAdapter(HouseModel.Images, new CarouselItemClickListener(CarouselRecycler, this.Activity, JsonConvert.SerializeObject(this.HouseModel))));

                    this.CarouselRecycler.ClearOnScrollListeners();
                    this.CarouselRecycler.AddOnScrollListener(new CarouselScrollListener());

                    if (this.CarouselRecycler.GetOnFlingListener() == null)
                    {
                        new PagerSnapHelper().AttachToRecyclerView(CarouselRecycler);
                    }

                    if (CarouselRecycler.GetAdapter() == null)
                    {
                        CarouselRecycler.SetAdapter(new CarouselAdapter(HouseModel.Images, new CarouselItemClickListener(CarouselRecycler, this.Activity, JsonConvert.SerializeObject(this.HouseModel))));
                        this.CarouselRecycler.GetAdapter().NotifyDataSetChanged();
                    }

                    this.CarouselRecycler.GetLayoutManager().SmoothScrollToPosition(CarouselRecycler, new RecyclerView.State(), 0);

                    this.PreviousImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.carousel_imageView_previous);
                    this.PreviousImageView.SetOnClickListener(new CarouselPreviousNextClickListener(CarouselRecycler));

                    this.NextImageView = this.View.FindViewById<AppCompatImageView>(Resource.Id.carousel_imageView_next);
                    this.NextImageView.SetOnClickListener(new CarouselPreviousNextClickListener(CarouselRecycler));

                    //Set the General Description Text
                    var generalDescriptionTextView = this.View.FindViewById<TextView>(Resource.Id.general_description_textview);
                    if (generalDescriptionTextView != null)
                    {
                        generalDescriptionTextView.TextFormatted = DroidUtils.FromHtml(HouseModel.GeneralDescription);
                    }

                    var generalDescriptionMoreTextView = this.View.FindViewById<TextView>(Resource.Id.general_description_more_textview);
                    if (generalDescriptionMoreTextView != null)
                    {
                        GeneralDescriptionMoreClickObservable?.Dispose();

                        GeneralDescriptionMoreClickObservable = Observable.FromEventPattern(
                                handler => generalDescriptionMoreTextView.Click += handler,
                                handler => generalDescriptionMoreTextView.Click -= handler)
                            .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                            .SelectMany(x => x.Take(1))
                            .SubscribeOn(TaskPoolScheduler.Default)
                            .ObserveOn(SynchronizationContext.Current)
                            .Subscribe(onNext: (obj) =>
                            {
                                var generalActivityIntent = new Intent(Application.Context, typeof(GeneralDescriptionActivity));
                                generalActivityIntent.PutExtra("houseModel", JsonConvert.SerializeObject(HouseModel));
                                this.Activity.StartActivity(generalActivityIntent);
                            });
                    }

                    //Set the Amenities
                    var amenitiesOnDisplay = HouseModel.Ammentities.Groups.SelectMany(g => g.Sections.Where(s => s.OnDisplay));
                    var totalAmenitiesOnDisplay = amenitiesOnDisplay.Count();
                    var column1Count = (int)Math.Ceiling((decimal)(totalAmenitiesOnDisplay / 2.0));
                    var column2Count = totalAmenitiesOnDisplay - column1Count;

                    var column1Amenities = amenitiesOnDisplay.Take(column1Count);
                    var column2Amenities = amenitiesOnDisplay.Skip(column1Count).Take(column2Count);

                    var amenitiesColumn1TextView = this.View.FindViewById<TextView>(Resource.Id.amentities_column1_textview);
                    if (amenitiesColumn1TextView != null)
                    {
                        var amenityTemplate = " &#8226; {0}";
                        var displayTexts = new List<string>();

                        foreach (var column1Amenity in column1Amenities)
                        {
                            var displayText = String.IsNullOrEmpty(column1Amenity.Title)
                                ? column1Amenity.Text
                                : column1Amenity.Title;
                            displayTexts.Add(string.Format(amenityTemplate, displayText));
                        }

                        amenitiesColumn1TextView.TextFormatted = DroidUtils.FromHtml(string.Join("<br/>", displayTexts.ToArray()));
                    }

                    var amenitiesColumn2TextView = this.View.FindViewById<TextView>(Resource.Id.amentities_column2_textview);
                    if (amenitiesColumn2TextView != null)
                    {
                        var amenityTemplate = " &#8226; {0}";
                        var displayTexts = new List<string>();

                        foreach (var column2Amenity in column2Amenities)
                        {
                            var displayText = string.IsNullOrEmpty(column2Amenity.Title)
                                ? column2Amenity.Text
                                : column2Amenity.Title;
                            displayTexts.Add(string.Format(amenityTemplate, displayText));
                        }

                        amenitiesColumn2TextView.TextFormatted = DroidUtils.FromHtml(string.Join("<br/>", displayTexts.ToArray()));
                    }

                    var amenitiesMoreTextView = this.View.FindViewById<TextView>(Resource.Id.amentities_more_textview);
                    if (amenitiesMoreTextView != null)
                    {
                        AmenitiesDescriptionMoreClickObservable?.Dispose();

                        AmenitiesDescriptionMoreClickObservable = Observable.FromEventPattern(
                                handler => amenitiesMoreTextView.Click += handler,
                                handler => amenitiesMoreTextView.Click -= handler)
                            .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                            .SelectMany(x => x.Take(1))
                            .SubscribeOn(TaskPoolScheduler.Default)
                            .ObserveOn(SynchronizationContext.Current)
                            .Subscribe(onNext: (obj) =>
                            {
                                var generalActivityIntent = new Intent(Application.Context, typeof(RoomAmenitiesActivity));
                                generalActivityIntent.PutExtra("houseModel", JsonConvert.SerializeObject(this.HouseModel));
                                this.Activity.StartActivity(generalActivityIntent);
                            });
                    }

                    //Set the Sleeping Arrangements
                    var sleepingRecyclerView = this.View.FindViewById<RecyclerView>(Resource.Id.sleeping_arrangements_recyclerView);
                    if (sleepingRecyclerView != null)
                    {
                        sleepingRecyclerView.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));
                        sleepingRecyclerView.SetAdapter(new SleepingArrangmentsAdapter(JsonConvert.SerializeObject(this.HouseModel)));
                    }
                }
            }
        }

        public void RecycleCarousel()
        {
            this.CarouselRecycler?.SetLayoutManager(null);
            this.CarouselRecycler?.SetAdapter(null);
            this.CarouselRecycler?.ClearOnScrollListeners();
        }

        public void DisposeSubscriptions()
        {
            GeneralDescriptionMoreClickObservable?.Dispose();
            AmenitiesDescriptionMoreClickObservable?.Dispose();

            this.CarouselRecycler?.ClearOnScrollListeners();

            this.PreviousImageView?.SetOnClickListener(null);
            this.NextImageView?.SetOnClickListener(null);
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
    }

    public class CarouselScrollListener : RecyclerView.OnScrollListener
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

    public class CarouselItemClickListener : Java.Lang.Object, View.IOnClickListener
    {
        private WeakReference<RecyclerView> carouselRecycler;
        private WeakReference<FragmentActivity> mainActivity;
        private string houseJsonModel;

        public CarouselItemClickListener(RecyclerView recycler, FragmentActivity activity, string houseJson)
        {
            this.carouselRecycler = new WeakReference<RecyclerView>(recycler);
            this.mainActivity = new WeakReference<FragmentActivity>(activity);
            this.houseJsonModel = houseJson;
        }

        public void OnClick(View v)
        {
            carouselRecycler.TryGetTarget(out var recycler);
            mainActivity.TryGetTarget(out var activity);

            if (recycler != null && activity != null)
            {
                var itemPosition = recycler.GetChildLayoutPosition(v);
                
                var carouselActivityIntent = new Intent(Application.Context, typeof(GalleryActivity));
                carouselActivityIntent.PutExtra("houseModel", this.houseJsonModel);
                carouselActivityIntent.PutExtra("galleryPosition", itemPosition);
                activity.StartActivityForResult(carouselActivityIntent, (int)RequestCodes.GalleryActivity);
            }
        }
    }

    public class CarouselPreviousNextClickListener : Java.Lang.Object, View.IOnClickListener
    {
        private WeakReference<RecyclerView> carouselRecycler;

        public CarouselPreviousNextClickListener(RecyclerView recycler)
        {
            this.carouselRecycler = new WeakReference<RecyclerView>(recycler);
        }

        public void OnClick(View v)
        {
            this.carouselRecycler.TryGetTarget(out var recycler);

            if (recycler != null)
            {
                var currentPosition = (recycler.GetLayoutManager() as LinearLayoutManager).FindFirstCompletelyVisibleItemPosition();

                var newPosition = default(int);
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
}