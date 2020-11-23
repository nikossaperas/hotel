namespace IlianthosHouses.Helpers
{
	public interface IServicesClient
	{
		void StartServices();
		void StopServices();
	}

	public class ServicesClient :IServicesClient
	{
		private FirebaseTransferInProgressService FirebaseTransferInProgressService { get; set; }

		private object lockerObject = new object();

		public ServicesClient()
		{
			this.FirebaseTransferInProgressService = new FirebaseTransferInProgressService();
		}

		public void StartServices()
		{
			lock (lockerObject)
			{
				this.FirebaseTransferInProgressService.Init();
			}
		}

		public void StopServices()
		{
			lock (lockerObject)
			{
				this.FirebaseTransferInProgressService.Stop();
			}
		}
	}
}