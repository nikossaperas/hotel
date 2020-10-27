using Hotel.Droid.Helpers;

namespace Hotel.Droid.Fragments
{
    public class HeliosFragment : BaseFragment
    {
        public override int getLayoutResourceId()
        {
            return Resource.Layout.fragment_helios;
        }

        public override DroidPages getPage()
        {
            return DroidPages.Helios;
        }
	}
}