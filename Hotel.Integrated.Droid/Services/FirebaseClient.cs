using System;
using System.Threading.Tasks;
using Android.Content;
using Android.Gms.Extensions;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Hotel.Integrated.Droid.Interfaces;
using Microsoft.AppCenter.Crashes;
using Xamarin.Essentials;

namespace Hotel.Integrated.Droid.Services
{
    public class FirebaseClient : IFirebaseClient
    {
        public FirebaseUser User { get; set; }

        public FirebaseDatabase Instance { get; set; }

        public FirebaseAuth AuthInstance { get; set; }

        public FirebaseClient(Context context)
        {
            try
            {
                FirebaseApp app = FirebaseApp.InitializeApp(context);

                this.Instance = FirebaseDatabase.GetInstance(app);
                this.AuthInstance = FirebaseAuth.GetInstance(app);

                Task.Run(async () => {
                    await FirebaseAuthorization();
                });                
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public async Task Authorize()
        {
            try
            {
                string useremail = await SecureStorage.GetAsync("FirebaseUserEmail");
                string userpassword = await SecureStorage.GetAsync("FirebaseUserPassword");
                if (!string.IsNullOrEmpty(useremail) && !string.IsNullOrEmpty(userpassword))
                {
                    IAuthResult authResult = await this.AuthInstance.SignInWithEmailAndPasswordAsync(useremail, userpassword);
                    User = authResult?.User;
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public void UnAuthorize()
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

                GetTokenResult tokenResult = await this.User.GetIdToken(true).AsAsync<GetTokenResult>();
                return tokenResult.Token;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }

            return null;
        }

        private async Task FirebaseAuthorization()
        {
            try
            {
                string useremail = await SecureStorage.GetAsync("FirebaseUserEmail");
                string userpassword = await SecureStorage.GetAsync("FirebaseUserPassword");
                if (!string.IsNullOrEmpty(useremail) && !string.IsNullOrEmpty(userpassword))
                {
                    IAuthResult authResult = await this.AuthInstance.SignInWithEmailAndPasswordAsync(useremail, userpassword);
                    this.User = authResult?.User;
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }

            if (this.User != null)
            {
                ServicesProvider.AndroidServicesClient.StartServices();
            }
        }
    }     
}