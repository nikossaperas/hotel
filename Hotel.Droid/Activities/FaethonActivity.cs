using Android.App;
using Android.Content.PM;
using Android.Views;
using Hotel.Droid.Helpers;

namespace Hotel.Droid.Activities
{
    [Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class FaethonActivity : HouseBaseActivity
    {
        public override int GetLayoutResourceId()
        {
            return Resource.Layout.fragment_faethon;
        }

        public override DroidPages GetPage()
        {
            return DroidPages.Faethon;
        }
	}
}