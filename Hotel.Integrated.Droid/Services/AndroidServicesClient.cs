using Hotel.Integrated.Droid.Interfaces;

namespace Hotel.Integrated.Droid.Services
{
	public class AndroidServicesClient : IAndroidServicesClient
	{
		//private FirebaseTransferInProgressService FirebaseTransferInProgressService { get; set; }

		private object lockerObject = new object();

		public AndroidServicesClient()
		{
			//this.FirebaseTransferInProgressService = new FirebaseTransferInProgressService();
		}

		public void StartServices()
		{
			//lock (lockerObject)
			//{
			//this.FirebaseTransferInProgressService.Init();
			//}
		}
		public void StopServices()
		{
			//lock (lockerObject)
			//{
			//this.FirebaseTransferInProgressService.Stop();
			//}
		}
	}
}