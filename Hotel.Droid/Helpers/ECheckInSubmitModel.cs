using Framework.Models;

namespace Hotel.Droid.Helpers
{
	public class ECheckInSubmitModel: ECheckInModel
	{		 
		public string ServerAPIToken { get;set;}
		 
		public string FirebaseUserToken { get;set;}
	}
}