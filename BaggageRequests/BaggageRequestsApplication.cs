using System;
using Android.App;
using Android.Runtime;

namespace BaggageRequests
{
#if DEBUG
	[Application(Debuggable = true)]
#else
	[Application(Debuggable = false)]
#endif
	public class BaggageRequestsApplication : Application
	{
		public BaggageRequestsApplication(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public override void OnCreate()
		{
			base.OnCreate();
		}
	}
}