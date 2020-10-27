using System;
using Android.Content;
using Android.Runtime;
using Android.Util;
using Android.Widget;

namespace Hotel.Droid.CustomViews
{
	public class ParallaxViewPager : Android.Support.V4.View.ViewPager
	{
		private ExtendedViewPagerScoller Scroller { get; set; }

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

		public void OverrideDuaration(bool overrideduration)
		{
			this.Scroller?.OverrideDuaration(overrideduration);
		}

		private void PostInitViewPager()
		{
			try
			{
				IntPtr ViewPagerClass = JNIEnv.FindClass("androidx/viewpager/widget/ViewPager");
				IntPtr mScrollerProperty = JNIEnv.GetFieldID(ViewPagerClass, "mScroller", "Landroid/widget/Scroller;");

				this.Scroller = new ExtendedViewPagerScoller(Context);

				JNIEnv.SetField(this.Handle, mScrollerProperty, this.Scroller.Handle);
			}
			catch (Java.Lang.Exception ex)
			{
				
			}
			catch (Exception)
			{

			}			
		}
	}

	class ExtendedViewPagerScoller : Scroller
	{
		private bool OverrideDuration = false;

		public ExtendedViewPagerScoller(Context context) : base(context)
		{
		}

		public void OverrideDuaration(bool overrideduration)
		{
			this.OverrideDuration = overrideduration;
		}

		public override void StartScroll(int startX, int startY, int dx, int dy, int duration)
		{
			var customduration = this.OverrideDuration ? 3000 : duration;

			base.StartScroll(startX, startY, dx, dy, customduration);
			this.OverrideDuration = false;
		}		
	}
}