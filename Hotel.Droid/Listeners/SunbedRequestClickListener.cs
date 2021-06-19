using Hotel.Droid.Activities;
using System;
using Framework.Common;
using System.Threading.Tasks;

namespace Hotel.Droid.Listeners
{
	public class SunbedRequestClickListener
	{
		private WeakReference<SunbedRequestActivity> WeakSunbedRequestActivity { get; set; }

		public SunbedRequestClickListener(SunbedRequestActivity sunbedRequestActivity)
		{
			this.WeakSunbedRequestActivity = new WeakReference<SunbedRequestActivity>(sunbedRequestActivity);
		}

		public async Task OnClick(string sunbed,Enums.SunbedRequestTimeInterval timeInterval,string day)
		{
			SunbedRequestActivity sunbedRequestActivity;
			if (this.WeakSunbedRequestActivity.TryGetTarget(out sunbedRequestActivity))
			{
				await sunbedRequestActivity.SubmitSunbedRequest(sunbed,timeInterval,day);
			}
		}
	}
}