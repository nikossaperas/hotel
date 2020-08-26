using Framework.Models.Stripe;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IStripeService
	{
		Task<bool> SubmitPayment(string requestKey, string requestType, string installationId, string paymentId,string userFirebaseToken);
		Task HandlePaymentWebHookCall(StripePaymentModel model);
	}
}
