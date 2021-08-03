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

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class WineRequestBasketActivity : AbstractActivity
	{
		private TextView TotalTextView {get;set;}
		private Button SendBarRequestButton {get;set;}
		private ProgressBar SendBarRequestProgressBar {get;set;}  
		private RecyclerView BarRequestRecyclerView {get;set;}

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

			//activity_wine_request_basket_submit_bar_request_button
			//activity_wine_request_basket_submit_request_progress
			//activity_wine_request_basket_recyclerView
			//activity_wine_request_basket_total_textview

			BindSubscriptions();
			InitFlow();
		}

		private void BindSubscriptions()
		{

		}

		private void InitFlow()
		{

		}

		public void DisposeSubscriptions()
		{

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