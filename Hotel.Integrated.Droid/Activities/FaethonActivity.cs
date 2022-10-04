using Android.App;
using Android.Content.PM;
using Android.Views;
using Framework.Common;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class FaethonActivity : HouseBaseActivity
    {
        public override int GetLayoutResourceId()
        {
            return Resource.Layout.fragment_faethon;
        }

        public override Enums.RoomTypes GetPage()
        {
            return Enums.RoomTypes.Faethon;
        }
	}
}