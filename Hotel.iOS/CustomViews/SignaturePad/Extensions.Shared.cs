using System;
using CoreGraphics;
using UIKit;

namespace Hotel.iOS.CustomViews.SignaturePad
{
	internal static class Extensions
	{
		public static CGSize GetSize(this UIImage image)
		{
			return image.Size;
		}

		public static void Invalidate(this UIView view)
		{
			view.SetNeedsDisplay();
		}

		public static void MoveTo(this UIBezierPath path, nfloat x, nfloat y)
		{
			path.MoveTo(new CGPoint(x, y));
		}

		public static void LineTo(this UIBezierPath path, nfloat x, nfloat y)
		{
			path.AddLineTo(new CGPoint(x, y));
		}

		public static CGSize GetSize(this UIView view)
		{
			return view.Bounds.Size;
		}
	}
}
