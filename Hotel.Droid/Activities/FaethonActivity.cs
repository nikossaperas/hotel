using Hotel.Droid.Helpers;

namespace Hotel.Droid.Activities
{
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