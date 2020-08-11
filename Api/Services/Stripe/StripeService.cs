using Api.Interfaces;
using System.Threading.Tasks;

namespace Api.Services.Stripe
{
	public class StripeService : IStripeService
	{
		public Task<bool> SubmitPayment(string requestKey, string requestType, string installationId, string paymentId)
		{
			return Task.FromResult(true);
		}
	}
}
