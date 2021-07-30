using System;
using Foundation;
using UIKit;

namespace Hotel.iOS
{
	public partial class WineRequestItemDetailsViewController : UIViewController
	{
		public string ProductId { get; set; }

		public WineRequestItemDetailsViewController (IntPtr handle) : base (handle)
		{
		}
	}
}
