namespace Framework.Common
{
	public static class Enums
	{
		public enum Role
		{
			Admin = 0,
			Driver = 1,
			Chef = 2
		}
		public enum BasicServiceRequestsStatus
		{
			Received = 0,//Received the request
			Accepted = 1,//Accepted by stuff to fulfill the request
			Declined = 2,//Declined by stuff
			UserCanceled = 6,//Canceled by client
		}
		
		public enum NotificationType
		{
			Event,
			Weather
		}
	}
}
