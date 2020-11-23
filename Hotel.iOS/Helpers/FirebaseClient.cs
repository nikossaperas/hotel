using System;
using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Database;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;

namespace IlianthosHouses.Helpers
{
    public interface IFirebaseClient
    {
        User User { get; set; }

        Database Instance { get; set; }

        Auth AuthInstance { get; set; }

        Task Authorize();

        void Unauthorize();

        Task<string> GetIdToken();
    }

    public class FirebaseClient : IFirebaseClient
    {
        public User User { get; set; }

        public Database Instance { get; set; }

        public Auth AuthInstance { get; set; }

        public FirebaseClient()
        {
            Firebase.Core.App.Configure();
            
            this.Instance = Database.DefaultInstance;
            this.AuthInstance = Auth.DefaultInstance;

            _ = Task.Factory.StartNew(async () =>
            {
                await Authorize();
            });
        }

        public async Task Authorize()
        {
            try
            {
                var useremail = await SecureStorage.GetAsync("FirebaseUserEmail");
                var userpassword = await SecureStorage.GetAsync("FirebaseUserPassword");
                
                if (useremail!=null && userpassword!=null)
                {
                    var authResult = await this.AuthInstance.SignInWithPasswordAsync(useremail.ToString(), userpassword.ToString());
                    this.User = authResult?.User;
                }
            }
            catch(Exception ex)
            {
                Crashes.TrackError(ex);
            }           
        }

        public void Unauthorize()
        {
           
            this.User = null;
        }

        public async Task<string> GetIdToken()
        {
	        try
	        {
		        if (this.User == null)
		        {
			        await Authorize();
		        }
		        var tokenResult = await this.User?.GetIdTokenAsync(true);
		        return tokenResult;
            }
	        catch (Exception ex)
	        {
                Crashes.TrackError(ex);
                return null;
	        }
        }
    } 
}