using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IFirebaseAuthService
	{
		void Start();
		Task<bool> VerifyFirebaseAuthToken(string receivedToken);

		Task<string> GetCustomToken();
	}
}
