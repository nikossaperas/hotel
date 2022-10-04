using Android.Text;
using Android.Text.Style;

namespace Hotel.Integrated.Droid.Helpers
{
	public class URLSpanNoUnderline : URLSpan
	{
		public URLSpanNoUnderline(String url) : base(url)
		{
		}
		public override void UpdateDrawState(TextPaint ds)
		{
			base.UpdateDrawState(ds);
			ds.UnderlineText = false;
		}
	}
}