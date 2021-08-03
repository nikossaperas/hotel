using System;
using System.Collections.Generic;
using Android.OS;
using Android.Views;
using Android.Widget;
using Android.App;
using Android.Content.PM;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Hotel.Droid.Interfaces;
using Framework.Helpers;
using Newtonsoft.Json;
using Framework.Common;
using Xamarin.Essentials;
using Google.Android.Material.Snackbar;
using System.Threading.Tasks;
using System.Net.Http;
using Microsoft.AppCenter.Crashes;
using System.Linq;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class WineRequestBasketActivity : AbstractActivity
	{
		private TextView OrderTotalTextView { get; set; }
		private Button SendBarRequestButton { get; set; }
		private ProgressBar SendBarRequestProgressBar { get; set; }
		private RecyclerView BarRequestRecycler { get; set; }

		private IDisposable basketSubscription;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_wine_request_basket);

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
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = GetString(Resource.String.WineRequest);

			this.OrderTotalTextView = this.FindViewById<TextView>(Resource.Id.activity_wine_request_basket_total_textview);
			this.SendBarRequestButton = this.FindViewById<Button>(Resource.Id.activity_wine_request_basket_submit_bar_request_button);
			this.SendBarRequestProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_wine_request_basket_submit_request_progress);
			this.BarRequestRecycler = this.FindViewById<RecyclerView>(Resource.Id.activity_wine_request_basket_recyclerView);

			if (this.OrderTotalTextView == null || this.SendBarRequestButton == null ||
				this.SendBarRequestProgressBar == null || this.BarRequestRecycler == null)
				return;

			if (this.BarRequestRecycler.GetLayoutManager() == null)
				this.BarRequestRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			this.BarRequestRecycler.SaveEnabled = true;
			this.BarRequestRecycler.NestedScrollingEnabled = false;

			BindSubscriptions();
			InitFlow();
		}

		private void BindSubscriptions()
		{
			this.SendBarRequestButton.Click += SendBarRequestButton_Click;

			this.basketSubscription?.Dispose();
			this.basketSubscription = ServicesProvider.WineRequestBasket.Notifications.Subscribe(onNext: (obj) =>
			{
				UpdateBasketView();
			});
		}

		private void UpdateBasketView()
		{
			if (ServicesProvider.WineRequestBasket.GetBasketCount() == 0)
			{
				Finish();
			}
			else
			{
				this.BarRequestRecycler.SetAdapter(new WineRequestBasketAdapter(ServicesProvider.WineRequestBasket.GetBasketItems().Select(b=>b.Clone()).ToList()));
				this.BarRequestRecycler.GetAdapter().NotifyDataSetChanged();

				this.OrderTotalTextView.Text = $"Total {Utils.MoneyDecimalToString(ServicesProvider.WineRequestBasket.GetBasketTotal())} €";
			}
		}

		private void SendBarRequestButton_Click(object sender, EventArgs e)
		{

		}

		private void InitFlow()
		{
			var basketCount = ServicesProvider.WineRequestBasket.GetBasketCount();
			if (basketCount == 0)
				Finish();

			this.BarRequestRecycler.SetAdapter(new WineRequestBasketAdapter(ServicesProvider.WineRequestBasket.GetBasketItems().Select(b=>b.Clone()).ToList()));
			this.BarRequestRecycler.GetAdapter().NotifyDataSetChanged();
			 
			this.OrderTotalTextView.Text = $"Total {Utils.MoneyDecimalToString(ServicesProvider.WineRequestBasket.GetBasketTotal())} €";
		}

		public void DisposeSubscriptions()
		{
			this.SendBarRequestButton.Click -= SendBarRequestButton_Click;
			this.basketSubscription?.Dispose();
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

		protected override void OnDestroy()
		{
			(this.BarRequestRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
			this.BarRequestRecycler?.GetAdapter()?.Dispose();
			this.BarRequestRecycler?.SetAdapter(null);

			base.OnDestroy();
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