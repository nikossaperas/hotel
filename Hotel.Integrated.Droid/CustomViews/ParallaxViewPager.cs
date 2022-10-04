using System;
using Android.Content;
using Android.Runtime;
using Android.Util;
using Android.Widget;
using AndroidX.ViewPager.Widget;
using Microsoft.AppCenter.Crashes;

namespace Hotel.Integrated.Droid.CustomViews
{
	public class ParallaxViewPager : ViewPager
	{
		private ExtendedViewPagerScroller scroller;

		public ParallaxViewPager(Context context) : base(context)
		{
			PostInitViewPager();
		}
		public ParallaxViewPager(Context context, IAttributeSet attrs) : base(context, attrs)
		{
			PostInitViewPager();
		}
		public ParallaxViewPager(IntPtr javaReference, JniHandleOwnership ownership) : base(javaReference, ownership)
		{
			PostInitViewPager();
		}

		public void OverrideDuration(bool duration)
		{
			this.scroller?.OverrideDuration(duration);
		}

		private void PostInitViewPager()
		{
			try
			{
				IntPtr ViewPagerClass = JNIEnv.FindClass("androidx/viewpager/widget/ViewPager");
				IntPtr mScrollerProperty = JNIEnv.GetFieldID(ViewPagerClass, "mScroller", "Landroid/widget/Scroller;");

				this.scroller = new ExtendedViewPagerScroller(Context);

				JNIEnv.SetField(this.Handle, mScrollerProperty, this.scroller.Handle);
			}
			catch (Java.Lang.Exception javaException)
			{
				Crashes.TrackError(javaException);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}			
		}
	}

	public class ExtendedViewPagerScroller : Scroller
	{
		private bool OverridenDuration = false;

		public ExtendedViewPagerScroller(Context context) : base(context)
		{
		}

		public void OverrideDuration(bool duration)
		{
			this.OverridenDuration = duration;
		}

		public override void StartScroll(int startX, int startY, int dx, int dy, int duration)
		{
			int customDuration = this.OverridenDuration ? 3000 : duration;

			base.StartScroll(startX, startY, dx, dy, customDuration);
			this.OverridenDuration = false;
		}		
	}
}