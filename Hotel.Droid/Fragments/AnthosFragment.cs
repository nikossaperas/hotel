using Hotel.Droid.Helpers;

namespace Hotel.Droid.Fragments
{
    public class AnthosFragment : BaseFragment
    {
        public override int getLayoutResourceId()
        {
            return Resource.Layout.fragment_anthos;
        }

        public override DroidPages getPage()
        {
            return DroidPages.Anthos;
        }
    }
}