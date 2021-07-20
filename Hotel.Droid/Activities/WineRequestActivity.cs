using System;
using System.Collections.Generic;
using System.Linq;
using Android.OS;
using Android.Views;
using Android.Widget;
using Firebase.Database;
using Android.Content;
using System.Reactive.Linq;
using Android.App;
using Android.Content.PM;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Hotel.Droid.Services;
using Hotel.Droid.Interfaces;
using Hotel.Droid.Listeners;
using Framework.Helpers;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class WineRequestActivity : AbstractActivity
	{
		private RecyclerView WinesRecycler { get; set; }

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_wine_request);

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
			this.WinesRecycler = this.FindViewById<RecyclerView>(Resource.Id.activity_wine_request_wines_recyclerView);

			if(this.WinesRecycler==null)
				return;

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

		protected override void OnDestroy()
		{
			(this.WinesRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
			this.WinesRecycler?.GetAdapter()?.Dispose();
			this.WinesRecycler?.SetAdapter(null);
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