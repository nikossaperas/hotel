using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Common;
using Framework.Helpers;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Hotel.Droid.Interfaces;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class HotelShopActivity : AbstractActivity
	{
		private Button CategoryButtonZero { get; set; }
		private Button CategoryButtonOne { get; set; }
		private Button CategoryButtonTwo { get; set; }
		private Button CategoryButtonThree { get; set; }
		private int SelectedCategoryIndex { get; set; }
		private TextView SelectedCategoryTextView { get; set; }
		private RecyclerView ProductsRecycler { get; set; }
		private ProgressBar ProductsProgressBar { get; set; }

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_hotel_shop);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
			if (titleBarView != null)
				this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			this.ProductsRecycler = this.FindViewById<RecyclerView>(Resource.Id.activity_hotel_shop_products_recyclerView);
			this.ProductsProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_hotel_shop_products_progress);
			this.CategoryButtonZero = this.FindViewById<Button>(Resource.Id.activity_hotel_shop_button_zero);
			this.CategoryButtonOne = this.FindViewById<Button>(Resource.Id.activity_hotel_shop_button_one);
			this.CategoryButtonTwo = this.FindViewById<Button>(Resource.Id.activity_hotel_shop_button_two);
			this.CategoryButtonThree = this.FindViewById<Button>(Resource.Id.activity_hotel_shop_button_three);
			this.SelectedCategoryTextView = this.FindViewById<TextView>(Resource.Id.activity_hotel_shop_category_txtView);
			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_hotel_shop_constraint_layout);

			if (this.ProductsRecycler == null || this.ProductsProgressBar == null
				|| this.CategoryButtonZero == null || this.CategoryButtonOne == null ||
				this.CategoryButtonTwo == null || this.CategoryButtonThree == null ||
				this.SelectedCategoryTextView == null || this.ParentView == null)
				return;

			this.ProductsRecycler.SaveEnabled = true;

			BindSubscriptions();
			InitFlow();
		}

		private void BindSubscriptions()
		{
			this.CategoryButtonZero.Click += CategoryButtonZero_Click;
			this.CategoryButtonOne.Click += CategoryButtonOne_Click;
			this.CategoryButtonTwo.Click += CategoryButtonTwo_Click;
			this.CategoryButtonThree.Click += CategoryButtonThree_Click;
		}

		private void CategoryButtonZero_Click(object sender, EventArgs e)
		{
			if (this.SelectedCategoryIndex == 0)
				return;

			ResetSelectedCategoryButton();
			this.SelectedCategoryIndex = 0;
			SetSelectedCategoryButton(0);
		}

		private void CategoryButtonOne_Click(object sender, EventArgs e)
		{
			if (this.SelectedCategoryIndex == 1)
				return;

			ResetSelectedCategoryButton();
			this.SelectedCategoryIndex = 1;
			SetSelectedCategoryButton(1);
			ShowCategoryProducts();
		}

		private void CategoryButtonTwo_Click(object sender, EventArgs e)
		{
			if (this.SelectedCategoryIndex == 2)
				return;

			ResetSelectedCategoryButton();
			this.SelectedCategoryIndex = 2;
			SetSelectedCategoryButton(2);
			ShowCategoryProducts();
		}

		private void CategoryButtonThree_Click(object sender, EventArgs e)
		{
			if (this.SelectedCategoryIndex == 3)
				return;

			ResetSelectedCategoryButton();
			this.SelectedCategoryIndex = 3;
			SetSelectedCategoryButton(3);
			ShowCategoryProducts();
		}

		private void ResetSelectedCategoryButton()
		{
			switch (this.SelectedCategoryIndex)
			{
				case 0:
					{
						this.CategoryButtonZero.SetTypeface(this.CategoryButtonZero.Typeface, Android.Graphics.TypefaceStyle.Normal);
						this.CategoryButtonZero.SetBackgroundResource(Resource.Drawable.rounded_rectangle_dark_and_light_no_border);
						break;
					}
				case 1:
					{
						this.CategoryButtonOne.SetTypeface(this.CategoryButtonZero.Typeface, Android.Graphics.TypefaceStyle.Normal);
						this.CategoryButtonOne.SetBackgroundResource(Resource.Drawable.rounded_rectangle_dark_and_light_no_border);
						break;
					}
				case 2:
					{
						this.CategoryButtonTwo.SetTypeface(this.CategoryButtonZero.Typeface, Android.Graphics.TypefaceStyle.Normal);
						this.CategoryButtonTwo.SetBackgroundResource(Resource.Drawable.rounded_rectangle_dark_and_light_no_border);
						break;
					}
				case 3:
					{
						this.CategoryButtonThree.SetTypeface(this.CategoryButtonZero.Typeface, Android.Graphics.TypefaceStyle.Normal);
						this.CategoryButtonThree.SetBackgroundResource(Resource.Drawable.rounded_rectangle_dark_and_light_no_border);
						break;
					}
				default:
					{
						break;
					}
			}
		}

		private void SetSelectedCategoryButton(int selectedIndex)
		{
			switch (selectedIndex)
			{
				case 0:
					{
						this.CategoryButtonZero.SetTypeface(this.CategoryButtonZero.Typeface, Android.Graphics.TypefaceStyle.Bold);
						this.CategoryButtonZero.SetBackgroundResource(Resource.Drawable.rounded_rectangle_dark_and_light);
						break;
					}
				case 1:
					{
						this.CategoryButtonOne.SetTypeface(this.CategoryButtonZero.Typeface, Android.Graphics.TypefaceStyle.Bold);
						this.CategoryButtonOne.SetBackgroundResource(Resource.Drawable.rounded_rectangle_dark_and_light);
						break;
					}
				case 2:
					{
						this.CategoryButtonTwo.SetTypeface(this.CategoryButtonZero.Typeface, Android.Graphics.TypefaceStyle.Bold);
						this.CategoryButtonTwo.SetBackgroundResource(Resource.Drawable.rounded_rectangle_dark_and_light);
						break;
					}
				case 3:
					{
						this.CategoryButtonThree.SetTypeface(this.CategoryButtonZero.Typeface, Android.Graphics.TypefaceStyle.Bold);
						this.CategoryButtonThree.SetBackgroundResource(Resource.Drawable.rounded_rectangle_dark_and_light);
						break;
					}
				default:
					{
						break;
					}
			}
		}

		private void ShowCategoryProducts()
		{
			this.ProductsRecycler.Visibility = ViewStates.Visible;
			this.ProductsProgressBar.Visibility = ViewStates.Gone;

			var categoryProductsJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelShopProducts.ToString());
			if (string.IsNullOrEmpty(categoryProductsJson))
			{
				var snackbar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthShort);
				snackbar.Show();
				return;
			}

			HotelShopProducts hotelShopCategoryProducts = JsonConvert.DeserializeObject<HotelShopProducts>(categoryProductsJson);

			HotelShopProductCategory selectedCategory = hotelShopCategoryProducts.ProductCategories.FirstOrDefault(c => c.Index == this.SelectedCategoryIndex);
			if (selectedCategory == null)
				return;

			this.SelectedCategoryTextView.Text = selectedCategory.CategoryName;

			if (this.ProductsRecycler.GetAdapter() == null)
				this.ProductsRecycler.SetAdapter(new HotelShopProductAdapter(hotelShopCategoryProducts.Clone()));

			(this.ProductsRecycler.GetAdapter() as HotelShopProductAdapter)?.SetSelectedCategoryIndex(this.SelectedCategoryIndex);
			this.ProductsRecycler.GetAdapter().NotifyDataSetChanged();
		}

		private void InitFlow()
		{
			this.SelectedCategoryIndex = default;

			var hotelShopProductCategoriesJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelShopProducts.ToString());
			if (string.IsNullOrEmpty(hotelShopProductCategoriesJson))
			{
				this.ProductsRecycler.Visibility = ViewStates.Gone;
				this.ProductsProgressBar.Visibility = ViewStates.Visible;

				_ = Task.Run(async () =>
				{
					HotelHttpClient httpClient = null;
					try
					{
						httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

						HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetHotelShopProductsUrl());

						string hotelShopProductsJsonString = resultsresponse.Content.ReadAsStringAsync().Result;

						ServicesProvider.Cache.Set(Enums.CacheItem.HotelShopProducts.ToString(), hotelShopProductsJsonString, TimeSpan.MaxValue);
					}
					catch (Exception ex)
					{
						Crashes.TrackError(ex);
					}
					finally
					{
						httpClient?.Dispose();
					}

					MainThread.BeginInvokeOnMainThread(() =>
					{
							ShowCategoryProducts();
					});
				});
			}
			else
			{
				ShowCategoryProducts();
			}
		}

		public void DisposeSubscriptions()
		{
			this.CategoryButtonZero.Click -= CategoryButtonZero_Click;
			this.CategoryButtonOne.Click -= CategoryButtonOne_Click;
			this.CategoryButtonTwo.Click -= CategoryButtonTwo_Click;
			this.CategoryButtonThree.Click -= CategoryButtonThree_Click;
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnDestroy()
		{
			(this.ProductsRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
			this.ProductsRecycler?.GetAdapter()?.Dispose();
			this.ProductsRecycler?.SetAdapter(null);

			base.OnDestroy();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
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
	}
}