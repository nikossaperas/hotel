using Android.Content;
using Android.Views.Animations;
using Android.Widget;

namespace Hotel.Integrated.Droid.CustomViews
{
	public class FixedSpeedScroller : Scroller
	{
		private int mDuration = 1500;//1,5 seconds

		public FixedSpeedScroller(Context cntx) : base(cntx)
		{

		}

		public FixedSpeedScroller(Context cntx, IInterpolator interpolator):base(context:cntx,interpolator:interpolator)
		{

		}

		public override void StartScroll(int startX, int startY, int dx, int dy)
		{
			base.StartScroll(startX, startY, dx, dy, mDuration);
		}

		public override void StartScroll(int startX, int startY, int dx, int dy, int duration)
		{
			base.StartScroll(startX, startY, dx, dy, mDuration);
		}
	}
}