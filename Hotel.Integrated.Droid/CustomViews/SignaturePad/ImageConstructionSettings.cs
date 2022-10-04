using NativeSize = System.Drawing.SizeF;
using NativeColor = Android.Graphics.Color;
using NativeNullableColor = System.Nullable<Android.Graphics.Color>;
 
namespace Hotel.Integrated.Droid.CustomViews
{
	public enum SizeOrScaleType
	{
		Size,
		Scale
	}

	public struct SizeOrScale
	{
		public SizeOrScale (float xy, SizeOrScaleType type)
		{
			X = xy;
			Y = xy;
			Type = type;
			KeepAspectRatio = true;
		}

		public SizeOrScale (float xy, SizeOrScaleType type, bool keepAspectRatio)
		{
			X = xy;
			Y = xy;
			Type = type;
			KeepAspectRatio = keepAspectRatio;
		}

		public SizeOrScale (NativeSize size, SizeOrScaleType type)
		{
			X = (float)size.Width;
			Y = (float)size.Height;
			Type = type;
			KeepAspectRatio = true;
		}

		public SizeOrScale (NativeSize size, SizeOrScaleType type, bool keepAspectRatio)
		{
			X = (float)size.Width;
			Y = (float)size.Height;
			Type = type;
			KeepAspectRatio = keepAspectRatio;
		}

		public SizeOrScale (float x, float y, SizeOrScaleType type)
		{
			X = x;
			Y = y;
			Type = type;
			KeepAspectRatio = true;
		}

		public SizeOrScale (float x, float y, SizeOrScaleType type, bool keepAspectRatio)
		{
			X = x;
			Y = y;
			Type = type;
			KeepAspectRatio = keepAspectRatio;
		}

		public float X { get; set; }

		public float Y { get; set; }

		public SizeOrScaleType Type { get; set; }

		public bool KeepAspectRatio { get; set; }

		public bool IsValid => X > 0 && Y > 0;

		public NativeSize GetScale (float width, float height)
		{
			if (Type == SizeOrScaleType.Scale)
			{
				return new NativeSize (X, Y);
			}
			else
			{
				return new NativeSize (X / width, Y / height);
			}
		}

		public NativeSize GetSize (float width, float height)
		{
			if (Type == SizeOrScaleType.Scale)
			{
				return new NativeSize (width * X, height * Y);
			}
			else
			{
				return new NativeSize (X, Y);
			}
		}

		public static implicit operator SizeOrScale (float scale)
		{
			return new SizeOrScale (scale, SizeOrScaleType.Scale);
		}

		public static implicit operator SizeOrScale (NativeSize size)
		{
			return new SizeOrScale ((float)size.Width, (float)size.Height, SizeOrScaleType.Size);
		}
	}

	public struct ImageConstructionSettings
	{ 
		internal static readonly NativeColor Black = NativeColor.Black;
		internal static readonly NativeColor Transparent = new NativeColor (0, 0, 0, 0);
 

		public static readonly bool DefaultShouldCrop = true;
		public static readonly SizeOrScale DefaultSizeOrScale = 1f;
		public static readonly NativeColor DefaultStrokeColor = Black;
		public static readonly NativeColor DefaultBackgroundColor = Transparent;
		public static readonly float DefaultStrokeWidth = 2f;
		public static readonly float DefaultPadding = 5f;

		public bool? ShouldCrop { get; set; }

		public SizeOrScale? DesiredSizeOrScale { get; set; }

		public NativeNullableColor StrokeColor { get; set; }

		public NativeNullableColor BackgroundColor { get; set; }

		public float? StrokeWidth { get; set; }

		public float? Padding { get; set; }

		internal void ApplyDefaults ()
		{
			ApplyDefaults (DefaultStrokeWidth, DefaultStrokeColor);
		}

		internal void ApplyDefaults (float strokeWidth, NativeColor strokeColor)
		{
			ShouldCrop = ShouldCrop ?? DefaultShouldCrop;
			DesiredSizeOrScale = DesiredSizeOrScale ?? DefaultSizeOrScale;
			StrokeColor = StrokeColor ?? strokeColor;
			BackgroundColor = BackgroundColor ?? DefaultBackgroundColor;
			StrokeWidth = StrokeWidth ?? strokeWidth;
			Padding = Padding ?? DefaultPadding;
		}
	}
}
