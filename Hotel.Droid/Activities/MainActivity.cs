using System;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Support.Design.Widget;
using Android.Support.V4.View;
using Android.Support.V4.Widget;
using Android.Support.V7.App;
using Android.Views;
using Android.Widget;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Android.Runtime;
using Xamarin.Essentials;
using FFImageLoading;
using FFImageLoading.Cache;
using Android.Gms.Common;
using Microsoft.AppCenter.Analytics;
using Google.Android.Material.Navigation;
using Hotel.Droid.Helpers;
using Framework.Models;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme.NoActionBar", ScreenOrientation = ScreenOrientation.Portrait)]
    public class MainActivity : AbstractActivity, NavigationView.IOnNavigationItemSelectedListener
    {
        private ViewFlipper MainViewFlipper;
        public List<House> HousesModel;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
       
            SetContentView(Resource.Layout.activity_main);
        
            
        }

        public DroidPages GetCurrentPage()
        {
            return (DroidPages)MainViewFlipper.DisplayedChild;
        }

        public void UpdateMenuForPartner()
        {

        }

        public bool OnNavigationItemSelected(IMenuItem menuItem)
		{
			throw new NotImplementedException();
		}
	}
}