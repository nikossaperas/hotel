using Hotel.Droid.Helpers;

namespace Hotel.Droid.Fragments
{
    public class FaethonFragment : BaseFragment
    {
        public override int getLayoutResourceId()
        {
            return Resource.Layout.fragment_faethon;
        }

        public override DroidPages getPage()
        {
            return DroidPages.Faethon;
        }
	}
}