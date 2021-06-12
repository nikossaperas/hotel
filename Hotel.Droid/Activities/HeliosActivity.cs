using Hotel.Droid.Helpers;

namespace Hotel.Droid.Activities
{
    public class HeliosActivity : HouseBaseActivity
    {
        public override int GetLayoutResourceId()
        {
            return Resource.Layout.fragment_helios;
        }

        public override DroidPages GetPage()
        {
            return DroidPages.Helios;
        }
	}
}