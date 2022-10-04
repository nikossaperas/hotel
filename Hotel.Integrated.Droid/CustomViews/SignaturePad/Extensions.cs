using Android.Graphics;
using Android.Views;

namespace Hotel.Integrated.Droid.CustomViews
{
	internal static class Extensions
	{
		public static System.Drawing.SizeF GetSize(this Bitmap image)
		{
			return new System.Drawing.SizeF(image.Width, image.Height);
		}

		public static System.Drawing.SizeF GetSize(this View view)
		{
			return new System.Drawing.SizeF(view.Width, view.Height);
		}
	}
}
