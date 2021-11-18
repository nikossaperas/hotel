using System.Collections.Generic;
using NativePoint = CoreGraphics.CGPoint;
using NativeColor = UIKit.UIColor;
using NativePath = UIKit.UIBezierPath;

namespace Hotel.iOS.CustomViews.SignaturePad
{
	internal class InkStroke
	{
		private NativeColor color;
		private float width;
		private IList<NativePoint> inkPoints;

		public InkStroke(NativePath path, IList<NativePoint> points, NativeColor color, float width)
		{
			Path = path;
			inkPoints = points;
			Color = color;
			Width = width;
		}

		public NativePath Path { get; private set; }

		public IList<NativePoint> GetPoints()
		{
			return inkPoints;
		}

		public NativeColor Color
		{
			get { return color; }
			set
			{
				color = value;
				IsDirty = true;
			}
		}

		public float Width
		{
			get { return width; }
			set
			{
				width = value;
				IsDirty = true;
			}
		}

		internal bool IsDirty { get; set; }
	}
}
