using Hotel.Droid.Helpers;

namespace Hotel.Droid.Fragments
{
    public class FaethonFragment : BaseFragment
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