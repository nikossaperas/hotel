using Hotel.Droid.Interfaces;
using Xamarin.Essentials;

namespace Hotel.Droid.Services
{
	public class ECheckInService : IECheckInService
	{
	    public bool IsECheckinServiceCompleted()
		{
			string isECheckinServiceCompleted = SecureStorage.GetAsync("ECheckInCopmleted").GetAwaiter().GetResult();
			if(string.IsNullOrEmpty(isECheckinServiceCompleted))
				return false;

			return bool.Parse(isECheckinServiceCompleted);
		}
		
		public void CompleteECheckIn()
		{			 
		   SecureStorage.SetAsync("ECheckInCopmleted", bool.TrueString).GetAwaiter().GetResult();
		}		
	}
}