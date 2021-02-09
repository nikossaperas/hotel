using Hotel.Droid.Helpers;

namespace Hotel.Droid.Fragments
{
    public class HeliosFragment : BaseFragment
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