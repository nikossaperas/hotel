using Firebase.Auth;
using Firebase.Database;
using System.Threading.Tasks;

namespace Hotel.iOS.Interfaces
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
}
