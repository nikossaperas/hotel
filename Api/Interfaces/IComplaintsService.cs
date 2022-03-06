using Framework.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IComplaintsService
	{
	   Task AddComplaint (Complaint complaint);

		Task<IEnumerable<Complaint>> GetComplaints();

		Task RespondToComplaint(ComplaintResponse complaintResponse);
	}
}
