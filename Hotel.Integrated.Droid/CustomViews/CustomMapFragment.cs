using Android.Gms.Maps;
using Android.OS;
using Android.Views;

namespace Hotel.Integrated.Droid.CustomViews
{
	public class CustomMapFragment : SupportMapFragment
	{
		public View mOriginalContentView;
		public TouchableWrapper mTouchView;

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			mOriginalContentView = base.OnCreateView(inflater, container, savedInstanceState);

			mTouchView = new TouchableWrapper(this.Activity);
			mTouchView.AddView(mOriginalContentView);
			return mTouchView;
		}

		public override View View => mOriginalContentView;

	}
}