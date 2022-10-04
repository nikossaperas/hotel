using System;
using Android.Content;
using Android.Runtime;
using Android.Util;
using Android.Widget;

namespace Hotel.Integrated.Droid.CustomViews
{
	public interface IParallaxScrollViewListener
	{
		void OnScrollChanged(ParallaxScrollView scrollView, int x, int y, int oldx, int oldy);
	}

	public class ParallaxScrollView : ScrollView
	{
		private IParallaxScrollViewListener ParallaxScrollViewListener = null;
		
		public ParallaxScrollView(Context context) : base(context)
		{
		}

		public ParallaxScrollView(Context context, IAttributeSet attrs) : base(context, attrs)
		{
		}

		public ParallaxScrollView(Context context, IAttributeSet attrs, int defStyleAttr) : base(context, attrs, defStyleAttr)
		{
		}

		public ParallaxScrollView(Context context, IAttributeSet attrs, int defStyleAttr, int defStyleRes) : base(context, attrs, defStyleAttr, defStyleRes)
		{
		}

		protected ParallaxScrollView(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public void SetScrollViewListener(IParallaxScrollViewListener parallaxScrollViewListener)
		{
			this.ParallaxScrollViewListener = parallaxScrollViewListener;
		}		

		protected override void OnScrollChanged(int l, int t, int oldl, int oldt)
		{
			base.OnScrollChanged(l,t,oldl,oldt);
            ParallaxScrollViewListener?.OnScrollChanged(this,l,t,oldl,oldt);
        }
	}
}