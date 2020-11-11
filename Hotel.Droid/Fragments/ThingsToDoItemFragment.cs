using System;
using System.Threading.Tasks;
using Android.OS;
using Android.Support.V7.Widget;
using Android.Text;
using Android.Text.Method;
using Android.Views;
using Android.Widget;
using FFImageLoading;
using Framework.Common;
using Framework.Models;
using Hotel.Droid.CustomViews;
using Hotel.Droid.Helpers;

namespace Hotel.Droid.Fragments
{
	public class ThingsToDoItemFragment : Android.Support.V4.App.Fragment
	{
		private ThingsToDoSingleItem ThingToDoItem;
		private AppCompatImageView ImageView;
		private TextView TitleTextView;

		private TextView TitleTextViewOne;
		private TextView DescriptionTextViewOne;
		private TextView MoreTextViewOne;

		private TextView TitleTextViewTwo;
		private TextView DescriptionTextViewTwo;
		private TextView MoreTextViewTwo;

		private TextView TitleTextViewThree;
		private TextView DescriptionTextViewThree;
		private TextView MoreTextViewThree;

		private TextView TitleTextViewFour;
		private TextView DescriptionTextViewFour;
		private TextView MoreTextViewFour;
		
		private TextView TitleTextViewFive;
		private TextView DescriptionTextViewFive;
		private TextView MoreTextViewFive;

		private TextView TitleTextViewSix;
		private TextView DescriptionTextViewSix;
		private TextView MoreTextViewSix;

		private TextView TitleTextViewSeven;
		private TextView DescriptionTextViewSeven;
		private TextView MoreTextViewSeven;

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
						this.ThingToDoItem = new ThingsToDoSingleItem("Rizes", Enums.ThingsToDo.Rizes, "Rizes");
					}
					else if (type == Enums.ThingsToDo.AroundMykonos.ToString())
					{
						this.ThingToDoItem = new ThingsToDoSingleItem("Around Mykonos", Enums.ThingsToDo.AroundMykonos,"Chora");
					}
					else if (type == Enums.ThingsToDo.HorseLand.ToString())
					{
						this.ThingToDoItem = new ThingsToDoSingleItem("Horse Land", Enums.ThingsToDo.HorseLand,"HorseRiding");
					}
					else if (type == Enums.ThingsToDo.Vioma.ToString())
					{
						this.ThingToDoItem = new ThingsToDoSingleItem("Vioma", Enums.ThingsToDo.Vioma, "Vioma");
					}
				}
			}
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			View view = inflater.Inflate(Resource.Layout.fragment_thingstodo_item, container, false);

			this.ImageView = view.FindViewById<AppCompatImageView>(Resource.Id.mainitem_imageView);

			_ = Task.Run(async () =>
			{
				try
				{
					string imageName = this.ThingToDoItem.GetImageName();

					await ImageService.Instance
						.LoadUrl(UIHelper.GetThingsToDoImageUrl(imageName))
						.Success(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.ThingsToDo.ToString(), imageName);})
						.Retry(3)
						.CacheKey(imageName)
						.FadeAnimation(true)
						.IntoAsync(this.ImageView);
				}
				catch (Exception)  
				{

				}
			});

			this.TitleTextView = view.FindViewById<TextView>(Resource.Id.mainitem_title);
			this.TitleTextView.Text = this.ThingToDoItem.GetTitle();


			this.TitleTextViewOne = view.FindViewById<TextView>(Resource.Id.mainitem_title_one);
			this.MoreTextViewOne = view.FindViewById<TextView>(Resource.Id.mainitem_more_one);
			this.DescriptionTextViewOne = view.FindViewById<TextView>(Resource.Id.mainitem_description_one);

			this.TitleTextViewTwo = view.FindViewById<TextView>(Resource.Id.mainitem_title_two);
			this.MoreTextViewTwo = view.FindViewById<TextView>(Resource.Id.mainitem_more_two);
			this.DescriptionTextViewTwo = view.FindViewById<TextView>(Resource.Id.mainitem_description_two);

			this.TitleTextViewThree = view.FindViewById<TextView>(Resource.Id.mainitem_title_three);
			this.MoreTextViewThree = view.FindViewById<TextView>(Resource.Id.mainitem_more_three);
			this.DescriptionTextViewThree = view.FindViewById<TextView>(Resource.Id.mainitem_description_three);

			this.TitleTextViewFour = view.FindViewById<TextView>(Resource.Id.mainitem_title_four);
			this.MoreTextViewFour = view.FindViewById<TextView>(Resource.Id.mainitem_more_four);
			this.DescriptionTextViewFour = view.FindViewById<TextView>(Resource.Id.mainitem_description_four);

			this.TitleTextViewFive = view.FindViewById<TextView>(Resource.Id.mainitem_title_five);
			this.MoreTextViewFive = view.FindViewById<TextView>(Resource.Id.mainitem_more_five);
			this.DescriptionTextViewFive = view.FindViewById<TextView>(Resource.Id.mainitem_description_five);
			
			this.TitleTextViewSix = view.FindViewById<TextView>(Resource.Id.mainitem_title_six);
			this.MoreTextViewSix = view.FindViewById<TextView>(Resource.Id.mainitem_more_six);
			this.DescriptionTextViewSix = view.FindViewById<TextView>(Resource.Id.mainitem_description_six);

			this.TitleTextViewSeven = view.FindViewById<TextView>(Resource.Id.mainitem_title_seven);
			this.MoreTextViewSeven = view.FindViewById<TextView>(Resource.Id.mainitem_more_seven);
			this.DescriptionTextViewSeven = view.FindViewById<TextView>(Resource.Id.mainitem_description_seven);
			
			switch (this.ThingToDoItem.GetType())
			{
				case Enums.ThingsToDo.Rizes:
					{
						this.TitleTextViewOne.Text = this.GetString(Resource.String.Rizes_Title_One);
						this.DescriptionTextViewOne.Text = this.GetString(Resource.String.Rizes_Description_One);
						this.MoreTextViewOne.Visibility = ViewStates.Gone;

						this.TitleTextViewTwo.Text = this.GetString(Resource.String.Rizes_Title_Two);
						this.DescriptionTextViewTwo.Text = this.GetString(Resource.String.Rizes_Description_Two);
						this.MoreTextViewTwo.Visibility = ViewStates.Gone;

						this.TitleTextViewThree.Text = this.GetString(Resource.String.Rizes_Title_Three);
						this.DescriptionTextViewThree.Text = this.GetString(Resource.String.Rizes_Description_Three);
						this.MoreTextViewThree.Visibility = ViewStates.Gone;

						this.TitleTextViewFour.Text = this.GetString(Resource.String.Rizes_Title_Four);
						this.DescriptionTextViewFour.Text = this.GetString(Resource.String.Rizes_Description_Four);

						SpannableString spannableText = GetNoUnderlinedLinkFromString(this.GetString(Resource.String.Rizes_More_Four));						
						this.MoreTextViewFour.TextFormatted = spannableText;
						this.MoreTextViewFour.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewFour.SetLinkTextColor(Android.Graphics.Color.White);

						this.MoreTextViewFour.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewFour.Visibility = ViewStates.Visible;

						this.TitleTextViewFive.Visibility = ViewStates.Gone;
						this.DescriptionTextViewFive.Visibility = ViewStates.Gone;
						this.MoreTextViewFive.Visibility = ViewStates.Gone;

						this.TitleTextViewSix.Visibility = ViewStates.Gone;
						this.DescriptionTextViewSix.Visibility = ViewStates.Gone;
						this.MoreTextViewSix.Visibility = ViewStates.Gone;

						this.TitleTextViewSeven.Visibility = ViewStates.Gone;
						this.DescriptionTextViewSeven.Visibility = ViewStates.Gone;
						this.MoreTextViewSeven.Visibility = ViewStates.Gone;

						break;
					}
				case Enums.ThingsToDo.Vioma:
					{
						this.TitleTextViewOne.Text = this.GetString(Resource.String.Vioma_Title_One);
						this.DescriptionTextViewOne.Text = this.GetString(Resource.String.Vioma_Description_One);
						this.MoreTextViewOne.Visibility = ViewStates.Gone;

						this.TitleTextViewTwo.Text = this.GetString(Resource.String.Vioma_Title_Two);
						this.DescriptionTextViewTwo.Text = this.GetString(Resource.String.Vioma_Description_Two);

						SpannableString spannableText = GetNoUnderlinedLinkFromString(this.GetString(Resource.String.Vioma_More_Two));
						this.MoreTextViewTwo.TextFormatted = spannableText;
						this.MoreTextViewTwo.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewTwo.SetLinkTextColor(Android.Graphics.Color.White);
						this.MoreTextViewTwo.Visibility = ViewStates.Visible;

						this.TitleTextViewThree.Visibility = ViewStates.Gone;
						this.DescriptionTextViewThree.Visibility = ViewStates.Gone;
						this.MoreTextViewThree.Visibility = ViewStates.Gone;

						this.TitleTextViewFour.Visibility = ViewStates.Gone;
						this.DescriptionTextViewFour.Visibility = ViewStates.Gone;
						this.MoreTextViewFour.Visibility = ViewStates.Gone;

						this.TitleTextViewFive.Visibility = ViewStates.Gone;
						this.DescriptionTextViewFive.Visibility = ViewStates.Gone;
						this.MoreTextViewFive.Visibility = ViewStates.Gone;

						this.TitleTextViewSix.Visibility = ViewStates.Gone;
						this.DescriptionTextViewSix.Visibility = ViewStates.Gone;
						this.MoreTextViewSix.Visibility = ViewStates.Gone;

						this.TitleTextViewSeven.Visibility = ViewStates.Gone;
						this.DescriptionTextViewSeven.Visibility = ViewStates.Gone;
						this.MoreTextViewSeven.Visibility = ViewStates.Gone;
						break;
					}
				case Enums.ThingsToDo.HorseLand:
					{
						this.TitleTextViewOne.Text = this.GetString(Resource.String.HorseLand_Title_One);
						this.DescriptionTextViewOne.Text = this.GetString(Resource.String.HorseLand_Description_One);
						this.MoreTextViewOne.Visibility = ViewStates.Gone;

						this.TitleTextViewTwo.Text = this.GetString(Resource.String.HorseLand_Title_Two);
						this.DescriptionTextViewTwo.Text = this.GetString(Resource.String.HorseLand_Description_Two);
						this.MoreTextViewTwo.Visibility = ViewStates.Gone;

						this.TitleTextViewThree.Text = this.GetString(Resource.String.HorseLand_Title_Three);
						this.DescriptionTextViewThree.Text = this.GetString(Resource.String.HorseLand_Description_Three);

						SpannableString spannableText = GetNoUnderlinedLinkFromString(this.GetString(Resource.String.HorseLand_More_Three));
						this.MoreTextViewThree.TextFormatted = spannableText;
						this.MoreTextViewThree.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewThree.SetLinkTextColor(Android.Graphics.Color.White);
						this.MoreTextViewThree.Visibility = ViewStates.Visible;

						this.TitleTextViewFour.Visibility = ViewStates.Gone;
						this.DescriptionTextViewFour.Visibility = ViewStates.Gone;
						this.MoreTextViewFour.Visibility = ViewStates.Gone;

						this.TitleTextViewFive.Visibility = ViewStates.Gone;
						this.DescriptionTextViewFive.Visibility = ViewStates.Gone;
						this.MoreTextViewFive.Visibility = ViewStates.Gone;

						this.TitleTextViewSix.Visibility = ViewStates.Gone;
						this.DescriptionTextViewSix.Visibility = ViewStates.Gone;
						this.MoreTextViewSix.Visibility = ViewStates.Gone;

						this.TitleTextViewSeven.Visibility = ViewStates.Gone;
						this.DescriptionTextViewSeven.Visibility = ViewStates.Gone;
						this.MoreTextViewSeven.Visibility = ViewStates.Gone;

						break;
					}
				case Enums.ThingsToDo.AroundMykonos:
					{
						this.TitleTextViewOne.Text = this.GetString(Resource.String.AroundMykonos_Title_One);
						this.DescriptionTextViewOne.Text = this.GetString(Resource.String.AroundMykonos_Description_One);
						SpannableString spannableText = GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_One));
						this.MoreTextViewOne.TextFormatted = spannableText;
						this.MoreTextViewOne.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewOne.SetLinkTextColor(Android.Graphics.Color.White);
						this.MoreTextViewOne.Visibility = ViewStates.Visible;

						this.TitleTextViewTwo.Text = this.GetString(Resource.String.AroundMykonos_Title_Two);
						this.DescriptionTextViewTwo.Text = this.GetString(Resource.String.AroundMykonos_Description_Two);
						SpannableString spannableText2 = GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_Two));
						this.MoreTextViewTwo.TextFormatted = spannableText2;
						this.MoreTextViewTwo.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewTwo.SetLinkTextColor(Android.Graphics.Color.White);
						this.MoreTextViewTwo.Visibility = ViewStates.Visible;

						this.TitleTextViewThree.Text = this.GetString(Resource.String.AroundMykonos_Title_Three);
						this.DescriptionTextViewThree.Text = this.GetString(Resource.String.AroundMykonos_Description_Three);
						SpannableString spannableText3 = GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_Three));
						this.MoreTextViewThree.TextFormatted = spannableText3;
						this.MoreTextViewThree.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewThree.SetLinkTextColor(Android.Graphics.Color.White);
						this.MoreTextViewThree.Visibility = ViewStates.Visible;


						this.TitleTextViewFour.Text = this.GetString(Resource.String.AroundMykonos_Title_Four);
						this.DescriptionTextViewFour.Text = this.GetString(Resource.String.AroundMykonos_Description_Four);
						SpannableString spannableText4 = GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_Four));
						this.MoreTextViewFour.TextFormatted = spannableText4;
						this.MoreTextViewFour.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewFour.SetLinkTextColor(Android.Graphics.Color.White);
						this.MoreTextViewFour.Visibility = ViewStates.Visible;

						this.TitleTextViewFive.Text = this.GetString(Resource.String.AroundMykonos_Title_Five);
						this.DescriptionTextViewFive.Text = this.GetString(Resource.String.AroundMykonos_Description_Five);
						SpannableString spannableText5 = GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_Five));
						this.MoreTextViewFive.TextFormatted = spannableText5;
						this.MoreTextViewFive.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewFive.SetLinkTextColor(Android.Graphics.Color.White);
						this.MoreTextViewFive.Visibility = ViewStates.Visible;


						this.TitleTextViewSix.Text = this.GetString(Resource.String.AroundMykonos_Title_Six);
						this.DescriptionTextViewSix.Text = this.GetString(Resource.String.AroundMykonos_Description_Six);						
						SpannableString spannableText6 = GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_Six));
						this.MoreTextViewSix.TextFormatted = spannableText6;
						this.MoreTextViewSix.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewSix.SetLinkTextColor(Android.Graphics.Color.White);
						this.MoreTextViewSix.Visibility = ViewStates.Visible;
						
						this.TitleTextViewSeven.Text = this.GetString(Resource.String.AroundMykonos_Title_Seven);
						this.DescriptionTextViewSeven.Text = this.GetString(Resource.String.AroundMykonos_Description_Seven);
						SpannableString spannableText7 = GetNoUnderlinedLinkFromString(this.GetString(Resource.String.AroundMykonos_More_Seven));
						this.MoreTextViewSeven.TextFormatted =  spannableText7;
						this.MoreTextViewSeven.MovementMethod = LinkMovementMethod.Instance;
						this.MoreTextViewSeven.SetLinkTextColor(Android.Graphics.Color.White);
						this.MoreTextViewSeven.Visibility = ViewStates.Visible;
						break;
					}
				default:
					{
						break;
					}
			}


			this.ScrollView = view.FindViewById<ParallaxScrollView>(Resource.Id.mainitem_scrollView);

			this.ScrollView.SetScrollViewListener(new ParallaxParallaxScrollViewListener());

			return view;
		}

		private SpannableString GetNoUnderlinedLinkFromString(string htmlUrl)
		{
			ISpanned UrlText = DroidUtils.FromHtml(htmlUrl);
			SpannableString spannableText = new SpannableString(UrlText);
			spannableText.SetSpan(new URLSpanNoUnderline(UrlText.ToString()), 0, UrlText.ToString().Length, 0);
			return spannableText;
		}
	}

	public class ParallaxParallaxScrollViewListener : IParallaxScrollViewListener
	{
		public void OnScrollChanged(ParallaxScrollView scrollView, int x, int y, int oldx, int oldy)
		{
			View view = scrollView.FindViewById<View>(Resource.Id.mainitem_imageView);
			view.TranslationY = (scrollView.ScrollY / 2);			
		}
	}
}