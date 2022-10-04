using Android.Content;
using Android.Views;
using Android.Widget;

namespace Hotel.Integrated.Droid.CustomViews
{
	public class TouchableWrapper: FrameLayout
	{
		private View.IOnTouchListener touchListener { get; set; }

		public TouchableWrapper(Context cntx):base(cntx)
		{

		}

		public void SetTouchListener(View.IOnTouchListener listener)
		{
			this.touchListener = listener;
		}

		public override bool DispatchTouchEvent(MotionEvent e)
		{
			switch (e.Action)
			{
				case MotionEventActions.Down:
					{
						this.touchListener?.OnTouch(null, e);						
						break;
					}

				case MotionEventActions.Move:
					{
						this.touchListener?.OnTouch(null, e);
						break;
					}
				case MotionEventActions.Up:
					{
						this.touchListener?.OnTouch(null, e);
						break;
					}
			}

			return base.DispatchTouchEvent(e);
		}
	}
}