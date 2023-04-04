using System;
using System.Threading.Tasks;
using Android.OS;
using Android.Text;
using Android.Text.Method;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using AndroidX.Fragment.App;
using FFImageLoading;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;

namespace Hotel.Droid.Fragments
{
    public class ThingsToDoItemFragment : Fragment
    {
        private ThingsToDoSingleItem thingToDoItem;
        private AppCompatImageView imageView;
        private AppCompatImageView loadingImageView;
        private TextView titleTextView;

        private TextView titleTextViewOne;
        private TextView descriptionTextViewOne;
        private TextView moreTextViewOne;

        private TextView titleTextViewTwo;
        private TextView descriptionTextViewTwo;
        private TextView moreTextViewTwo;

        private TextView titleTextViewThree;
        private TextView descriptionTextViewThree;
        private TextView moreTextViewThree;

        private TextView titleTextViewFour;
        private TextView descriptionTextViewFour;
        private TextView moreTextViewFour;

        private TextView titleTextViewFive;
        private TextView descriptionTextViewFive;
        private TextView moreTextViewFive;

        private TextView titleTextViewSix;
        private TextView descriptionTextViewSix;
        private TextView moreTextViewSix;

        private TextView titleTextViewSeven;
        private TextView descriptionTextViewSeven;
        private TextView moreTextViewSeven;

        private ParallaxScrollView ScrollView;

        public ThingsToDoItemFragment()
        {
            // Required empty public constructor
        }

        public static ThingsToDoItemFragment GetNewInstance(string type)
        {
            ThingsToDoItemFragment fragment = new ThingsToDoItemFragment();
            Bundle arguments = new Bundle();
            arguments.PutString("type", type);
            fragment.Arguments = arguments;
            return fragment;
        }

        public override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            if (base.Arguments != null)
            {
                string type = base.Arguments.GetString("type");
                if (!string.IsNullOrEmpty(type))
                {
                    if (type == Enums.ThingsToDo.Rizes.ToString())
                    {
                        this.thingToDoItem = new ThingsToDoSingleItem("Rizes", Enums.ThingsToDo.Rizes, "Rizes");
                    }
                    else if (type == Enums.ThingsToDo.AroundMykonos.ToString())
                    {
                        this.thingToDoItem = new ThingsToDoSingleItem("Around Mykonos", Enums.ThingsToDo.AroundMykonos, "Chora");
                    }
                    else if (type == Enums.ThingsToDo.HorseLand.ToString())
                    {
                        this.thingToDoItem = new ThingsToDoSingleItem("Horse Land", Enums.ThingsToDo.HorseLand, "HorseRiding");
                    }
                    else if (type == Enums.ThingsToDo.Vioma.ToString())
                    {
                        this.thingToDoItem = new ThingsToDoSingleItem("Vioma", Enums.ThingsToDo.Vioma, "Vioma");
                    }
                    else if (type == Enums.ThingsToDo.Cruises.ToString())
                    {
                        this.thingToDoItem = new ThingsToDoSingleItem("Cruises", Enums.ThingsToDo.Cruises, "Cruises");
                    }
                }
            }
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            View view = inflater.Inflate(Resource.Layout.fragment_thingstodo_item, container, false);

            this.imageView = view.FindViewById<AppCompatImageView>(Resource.Id.mainitem_imageView);
            this.loadingImageView = view.FindViewById<AppCompatImageView>(Resource.Id.mainitem_loading_imageView);

            this.titleTextView = view.FindViewById<TextView>(Resource.Id.mainitem_title);

            this.titleTextViewOne = view.FindViewById<TextView>(Resource.Id.mainitem_title_one);
            this.moreTextViewOne = view.FindViewById<TextView>(Resource.Id.mainitem_more_one);
            this.descriptionTextViewOne = view.FindViewById<TextView>(Resource.Id.mainitem_description_one);

            this.titleTextViewTwo = view.FindViewById<TextView>(Resource.Id.mainitem_title_two);
            this.moreTextViewTwo = view.FindViewById<TextView>(Resource.Id.mainitem_more_two);
            this.descriptionTextViewTwo = view.FindViewById<TextView>(Resource.Id.mainitem_description_two);

            this.titleTextViewThree = view.FindViewById<TextView>(Resource.Id.mainitem_title_three);
            this.moreTextViewThree = view.FindViewById<TextView>(Resource.Id.mainitem_more_three);
            this.descriptionTextViewThree = view.FindViewById<TextView>(Resource.Id.mainitem_description_three);

            this.titleTextViewFour = view.FindViewById<TextView>(Resource.Id.mainitem_title_four);
            this.moreTextViewFour = view.FindViewById<TextView>(Resource.Id.mainitem_more_four);
            this.descriptionTextViewFour = view.FindViewById<TextView>(Resource.Id.mainitem_description_four);

            this.titleTextViewFive = view.FindViewById<TextView>(Resource.Id.mainitem_title_five);
            this.moreTextViewFive = view.FindViewById<TextView>(Resource.Id.mainitem_more_five);
            this.descriptionTextViewFive = view.FindViewById<TextView>(Resource.Id.mainitem_description_five);

            this.titleTextViewSix = view.FindViewById<TextView>(Resource.Id.mainitem_title_six);
            this.moreTextViewSix = view.FindViewById<TextView>(Resource.Id.mainitem_more_six);
            this.descriptionTextViewSix = view.FindViewById<TextView>(Resource.Id.mainitem_description_six);

            this.titleTextViewSeven = view.FindViewById<TextView>(Resource.Id.mainitem_title_seven);
            this.moreTextViewSeven = view.FindViewById<TextView>(Resource.Id.mainitem_more_seven);
            this.descriptionTextViewSeven = view.FindViewById<TextView>(Resource.Id.mainitem_description_seven);

            if (this.titleTextView == null || this.titleTextViewOne == null || this.moreTextViewOne == null || this.descriptionTextViewOne == null ||
                this.titleTextViewTwo == null || this.moreTextViewTwo == null || this.descriptionTextViewTwo == null ||
                this.titleTextViewThree == null || this.moreTextViewThree == null ||
                this.descriptionTextViewThree == null ||
                this.titleTextViewFour == null || this.moreTextViewFour == null ||
                this.descriptionTextViewFour == null ||
                this.titleTextViewFive == null || this.moreTextViewFive == null ||
                this.descriptionTextViewFive == null ||
                this.titleTextViewSix == null || this.moreTextViewSix == null || this.descriptionTextViewSix == null ||
                this.titleTextViewSeven == null || this.moreTextViewSeven == null ||
                this.descriptionTextViewSeven == null || this.imageView == null || this.loadingImageView == null)
                return view;

            this.titleTextView.Text = this.thingToDoItem.GetTitle();

            switch (this.thingToDoItem.GetItemType())
            {
                case Enums.ThingsToDo.Rizes:
                    {
                        this.titleTextViewOne.Text = this.GetString(Resource.String.Rizes_Title_One);
                        this.descriptionTextViewOne.Text = this.GetString(Resource.String.Rizes_Description_One);
                        this.moreTextViewOne.Visibility = ViewStates.Gone;

                        this.titleTextViewTwo.Text = this.GetString(Resource.String.Rizes_Title_Two);
                        this.descriptionTextViewTwo.Text = this.GetString(Resource.String.Rizes_Description_Two);
                        this.moreTextViewTwo.Visibility = ViewStates.Gone;

                        this.titleTextViewThree.Text = this.GetString(Resource.String.Rizes_Title_Three);
                        this.descriptionTextViewThree.Text = this.GetString(Resource.String.Rizes_Description_Three);
                        this.moreTextViewThree.Visibility = ViewStates.Gone;

                        this.titleTextViewFour.Text = this.GetString(Resource.String.Rizes_Title_Four);
                        this.descriptionTextViewFour.Text = this.GetString(Resource.String.Rizes_Description_Four);

                        SpannableString spannableText = DroidUtils.GetNoUnderlinedLinkFromString(this.GetString(Resource.String.Rizes_More_Four));
                        this.moreTextViewFour.TextFormatted = spannableText;
                        this.moreTextViewFour.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewFour.SetLinkTextColor(Android.Graphics.Color.Black);

                        this.moreTextViewFour.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewFour.Visibility = ViewStates.Visible;

                        this.titleTextViewFive.Visibility = ViewStates.Gone;
                        this.descriptionTextViewFive.Visibility = ViewStates.Gone;
                        this.moreTextViewFive.Visibility = ViewStates.Gone;

                        this.titleTextViewSix.Visibility = ViewStates.Gone;
                        this.descriptionTextViewSix.Visibility = ViewStates.Gone;
                        this.moreTextViewSix.Visibility = ViewStates.Gone;

                        this.titleTextViewSeven.Visibility = ViewStates.Gone;
                        this.descriptionTextViewSeven.Visibility = ViewStates.Gone;
                        this.moreTextViewSeven.Visibility = ViewStates.Gone;

                        break;
                    }
                case Enums.ThingsToDo.Vioma:
                    {
                        this.titleTextViewOne.Text = this.GetString(Resource.String.Vioma_Title_One);
                        this.descriptionTextViewOne.Text = this.GetString(Resource.String.Vioma_Description_One);
                        this.moreTextViewOne.Visibility = ViewStates.Gone;

                        this.titleTextViewTwo.Text = this.GetString(Resource.String.Vioma_Title_Two);
                        this.descriptionTextViewTwo.Text = this.GetString(Resource.String.Vioma_Description_Two);

                        SpannableString spannableText = DroidUtils.GetNoUnderlinedLinkFromString(this.GetString(Resource.String.Vioma_More_Two));
                        this.moreTextViewTwo.TextFormatted = spannableText;
                        this.moreTextViewTwo.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewTwo.SetLinkTextColor(Android.Graphics.Color.Black);
                        this.moreTextViewTwo.Visibility = ViewStates.Visible;

                        this.titleTextViewThree.Visibility = ViewStates.Gone;
                        this.descriptionTextViewThree.Visibility = ViewStates.Gone;
                        this.moreTextViewThree.Visibility = ViewStates.Gone;

                        this.titleTextViewFour.Visibility = ViewStates.Gone;
                        this.descriptionTextViewFour.Visibility = ViewStates.Gone;
                        this.moreTextViewFour.Visibility = ViewStates.Gone;

                        this.titleTextViewFive.Visibility = ViewStates.Gone;
                        this.descriptionTextViewFive.Visibility = ViewStates.Gone;
                        this.moreTextViewFive.Visibility = ViewStates.Gone;

                        this.titleTextViewSix.Visibility = ViewStates.Gone;
                        this.descriptionTextViewSix.Visibility = ViewStates.Gone;
                        this.moreTextViewSix.Visibility = ViewStates.Gone;

                        this.titleTextViewSeven.Visibility = ViewStates.Gone;
                        this.descriptionTextViewSeven.Visibility = ViewStates.Gone;
                        this.moreTextViewSeven.Visibility = ViewStates.Gone;
                        break;
                    }
                case Enums.ThingsToDo.HorseLand:
                    {
                        this.titleTextViewOne.Text = this.GetString(Resource.String.HorseLand_Title_One);
                        this.descriptionTextViewOne.Text = this.GetString(Resource.String.HorseLand_Description_One);
                        this.moreTextViewOne.Visibility = ViewStates.Gone;

                        this.titleTextViewTwo.Text = this.GetString(Resource.String.HorseLand_Title_Two);
                        this.descriptionTextViewTwo.Text = this.GetString(Resource.String.HorseLand_Description_Two);
                        this.moreTextViewTwo.Visibility = ViewStates.Gone;

                        this.titleTextViewThree.Text = this.GetString(Resource.String.HorseLand_Title_Three);
                        this.descriptionTextViewThree.Text = this.GetString(Resource.String.HorseLand_Description_Three);

                        SpannableString spannableText = DroidUtils.GetNoUnderlinedLinkFromString(this.GetString(Resource.String.HorseLand_More_Three));
                        this.moreTextViewThree.TextFormatted = spannableText;
                        this.moreTextViewThree.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewThree.SetLinkTextColor(Android.Graphics.Color.Black);
                        this.moreTextViewThree.Visibility = ViewStates.Visible;

                        this.titleTextViewFour.Visibility = ViewStates.Gone;
                        this.descriptionTextViewFour.Visibility = ViewStates.Gone;
                        this.moreTextViewFour.Visibility = ViewStates.Gone;

                        this.titleTextViewFive.Visibility = ViewStates.Gone;
                        this.descriptionTextViewFive.Visibility = ViewStates.Gone;
                        this.moreTextViewFive.Visibility = ViewStates.Gone;

                        this.titleTextViewSix.Visibility = ViewStates.Gone;
                        this.descriptionTextViewSix.Visibility = ViewStates.Gone;
                        this.moreTextViewSix.Visibility = ViewStates.Gone;

                        this.titleTextViewSeven.Visibility = ViewStates.Gone;
                        this.descriptionTextViewSeven.Visibility = ViewStates.Gone;
                        this.moreTextViewSeven.Visibility = ViewStates.Gone;

                        break;
                    }
                case Enums.ThingsToDo.AroundMykonos:
                    {
                        this.titleTextViewOne.Text = this.GetString(Resource.String.AroundMykonos_Title_One);
                        this.descriptionTextViewOne.Text = this.GetString(Resource.String.AroundMykonos_Description_One);
                        SpannableString spannableText = DroidUtils.GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_One));
                        this.moreTextViewOne.TextFormatted = spannableText;
                        this.moreTextViewOne.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewOne.SetLinkTextColor(Android.Graphics.Color.Black);
                        this.moreTextViewOne.Visibility = ViewStates.Gone;

                        this.titleTextViewTwo.Text = this.GetString(Resource.String.AroundMykonos_Title_Four);
                        this.descriptionTextViewTwo.Text = this.GetString(Resource.String.AroundMykonos_Description_Four);
                        SpannableString spannableText4 = DroidUtils.GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_Four));
                        this.moreTextViewTwo.TextFormatted = spannableText4;
                        this.moreTextViewTwo.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewTwo.SetLinkTextColor(Android.Graphics.Color.Black);
                        this.moreTextViewTwo.Visibility = ViewStates.Gone;

                        this.titleTextViewThree.Text = this.GetString(Resource.String.AroundMykonos_Title_Five);
                        this.descriptionTextViewThree.Text = this.GetString(Resource.String.AroundMykonos_Description_Five);
                        SpannableString spannableText5 = DroidUtils.GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_Five));
                        this.moreTextViewThree.TextFormatted = spannableText5;
                        this.moreTextViewThree.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewThree.SetLinkTextColor(Android.Graphics.Color.Black);
                        this.moreTextViewThree.Visibility = ViewStates.Gone;

                        this.titleTextViewFour.Text = this.GetString(Resource.String.AroundMykonos_Title_Six);
                        this.descriptionTextViewFour.Text = this.GetString(Resource.String.AroundMykonos_Description_Six);
                        SpannableString spannableText6 = DroidUtils.GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_Six));
                        this.moreTextViewFour.TextFormatted = spannableText6;
                        this.moreTextViewFour.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewFour.SetLinkTextColor(Android.Graphics.Color.Black);
                        this.moreTextViewFour.Visibility = ViewStates.Gone;

                        this.titleTextViewFive.Text = this.GetString(Resource.String.AroundMykonos_Title_Seven);
                        this.descriptionTextViewFive.Text = this.GetString(Resource.String.AroundMykonos_Description_Seven);
                        SpannableString spannableText7 = DroidUtils.GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_Seven));
                        this.moreTextViewFive.TextFormatted = spannableText7;
                        this.moreTextViewFive.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewFive.SetLinkTextColor(Android.Graphics.Color.Black);
                        this.moreTextViewFive.Visibility = ViewStates.Visible;

                        this.titleTextViewSix.Visibility = ViewStates.Gone;
                        this.descriptionTextViewSix.Visibility = ViewStates.Gone;
                        this.moreTextViewSix.Visibility = ViewStates.Gone;

                        this.titleTextViewSeven.Visibility = ViewStates.Gone;
                        this.descriptionTextViewSeven.Visibility = ViewStates.Gone;
                        this.moreTextViewSeven.Visibility = ViewStates.Gone;
                        break;
                    }
                case Enums.ThingsToDo.Cruises:
                    {
                        this.titleTextViewOne.Text = this.GetString(Resource.String.CruisesMykonos_Title_One);
                        this.descriptionTextViewOne.Text = this.GetString(Resource.String.CruisesMykonos_Description_One);
                        SpannableString spannableText = DroidUtils.GetNoUnderlinedLinkFromString(this.GetString(Resource.String.CruisesMykonos_More_One));
                        this.moreTextViewOne.TextFormatted = spannableText;
                        this.moreTextViewOne.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewOne.SetLinkTextColor(Android.Graphics.Color.Black);
                        this.moreTextViewOne.Visibility = ViewStates.Gone;

                        this.titleTextViewTwo.Text = this.GetString(Resource.String.CruisesMykonos_Title_Two);
                        this.descriptionTextViewTwo.Text = this.GetString(Resource.String.CruisesMykonos_Description_Two);
                        SpannableString spannableText2 = DroidUtils.GetNoUnderlinedLinkFromString(this.GetString(Resource.String.CruisesMykonos_More_Two));
                        this.moreTextViewTwo.TextFormatted = spannableText2;
                        this.moreTextViewTwo.MovementMethod = LinkMovementMethod.Instance;
                        this.moreTextViewTwo.SetLinkTextColor(Android.Graphics.Color.Black);
                        this.moreTextViewTwo.Visibility = ViewStates.Visible;

                        this.titleTextViewThree.Visibility = ViewStates.Gone;
                        this.descriptionTextViewThree.Visibility = ViewStates.Gone;
                        this.moreTextViewThree.Visibility = ViewStates.Gone;

                        this.titleTextViewFour.Visibility = ViewStates.Gone;
                        this.descriptionTextViewFour.Visibility = ViewStates.Gone;
                        this.moreTextViewFour.Visibility = ViewStates.Gone;

                        this.titleTextViewFive.Visibility = ViewStates.Gone;
                        this.descriptionTextViewFive.Visibility = ViewStates.Gone;
                        this.moreTextViewFive.Visibility = ViewStates.Gone;

                        this.titleTextViewSix.Visibility = ViewStates.Gone;
                        this.descriptionTextViewSix.Visibility = ViewStates.Gone;
                        this.moreTextViewSix.Visibility = ViewStates.Gone;

                        this.titleTextViewSeven.Visibility = ViewStates.Gone;
                        this.descriptionTextViewSeven.Visibility = ViewStates.Gone;
                        this.moreTextViewSeven.Visibility = ViewStates.Gone;

                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            this.ScrollView = view.FindViewById<ParallaxScrollView>(Resource.Id.mainitem_scrollView);

            this.ScrollView.SetScrollViewListener(new ParallaxScrollViewListener());

            string imageName = this.thingToDoItem.GetImageName();

            SetLoadingImage(imageName);
            SetImage(imageName);

            return view;
        }

        private void SetLoadingImage(string imageName)
        {
            try
            {
                int height = UIHelper.GetStandardImageHalfHeightInPixels();

                //If the image is in cache do not add the Loading Image
                if (ServicesProvider.ImageKeysHolder.IsImageInCache(imageName, Enums.ImageType.ThingsToDo.ToString()))
                    return;

                if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"ImageLoading_{default(int)}_{height}", Enums.ImageType.Common.ToString()))
                {
                    UIHelper.PreloadRequiredImage("ImageLoading", default(int), height);
                    return;
                }
                else
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        if (this.loadingImageView == null)
                            return;

                        ImageService.Instance
                       .LoadUrl(Urls.GetGifImageUrl("ImageLoading", default(int), height))
                       .CacheKey($"ImageLoading_{default(int)}_{height}")
                       .DownSample(default(int), height)
                       .Retry(Constants.ImageRetryAttempts)
                       .Into(this.loadingImageView);

                    });
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        private void SetImage(string imageName)
        {
            Task.Run(async () =>
            {
                try
                {
                    string thingsToDoImageName = imageName;

                    await ImageService.Instance
                        .LoadUrl(Urls.GetThingsToDoImageUrl(thingsToDoImageName))
                        .Success(() =>
                        {
                            Task.Run(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.ThingsToDo.ToString(), thingsToDoImageName); });
                        })
                        .Retry(Constants.ImageRetryAttempts)
                        .CacheKey(thingsToDoImageName)
                        .FadeAnimation(true)
                        .IntoAsync(this.imageView);

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        this.loadingImageView.SetImageDrawable(null);
                    });
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            });
        }

        private class ParallaxScrollViewListener : IParallaxScrollViewListener
        {
            public void OnScrollChanged(ParallaxScrollView scrollView, int x, int y, int oldx, int oldy)
            {
                View view = scrollView.FindViewById<View>(Resource.Id.mainitem_imageView);
                view.TranslationY = (scrollView.ScrollY / 2);
            }
        }

        public void DisposeSubscriptions()
        {
            if (this.ScrollView != null)
                this.ScrollView.SetScrollViewListener(null);
        }
    }
}