using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Database;

namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IFirebaseClient
	{
		FirebaseUser User { get; set; }

		FirebaseDatabase Instance { get; set; }

		FirebaseAuth AuthInstance { get; set; }

		Task Authorize();

		void UnAuthorize();

		Task<string> GetIdToken();
	}
}