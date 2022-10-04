using Android.Webkit;
using Hotel.Integrated.Droid.Interfaces;

namespace Hotel.Integrated.Droid.Helpers
{
	public class HotelWebViewClient : WebViewClient
	{
		private IWebViewPageListener WebViewListener { get; set; }

		public HotelWebViewClient() : base()
		{

		}

		public HotelWebViewClient(IWebViewPageListener listener) : base()
		{
			this.WebViewListener = listener;
		}

		public override bool ShouldOverrideUrlLoading(WebView view, IWebResourceRequest request)
		{
			view.LoadUrl(request.Url.ToString());
			return false;
		}

		public override void OnPageStarted(WebView view, string url, Android.Graphics.Bitmap favicon)
		{
			this.WebViewListener?.PageStarted();
			base.OnPageStarted(view, url, favicon);
		}

		public override void OnPageFinished(WebView view, string url)
		{
			this.WebViewListener?.PageFinished();
			base.OnPageFinished(view, url);
		}

		protected override void Dispose(bool disposing)
		{
			this.WebViewListener?.Dispose();
			this.WebViewListener = null;
			base.Dispose(disposing);
		}

		public void DisposeSubscriptions()
		{
			this.WebViewListener?.Dispose();
			this.WebViewListener = null;
		}
	}
}