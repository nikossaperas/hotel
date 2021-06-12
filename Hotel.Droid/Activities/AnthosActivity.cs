using Hotel.Droid.Helpers;

namespace Hotel.Droid.Activities
{
    public class AnthosActivity : HouseBaseActivity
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