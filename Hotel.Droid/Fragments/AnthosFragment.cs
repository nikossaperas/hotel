using Hotel.Droid.Helpers;

namespace Hotel.Droid.Fragments
{
    public class AnthosFragment : BaseFragment
    {
        public override int GetLayoutResourceId()
        {
            return Resource.Layout.fragment_anthos;
        }

        public override DroidPages GetPage()
        {
            return DroidPages.Anthos;
        }
    }
}