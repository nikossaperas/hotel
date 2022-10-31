using Framework.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IComplaintsService
	{
	    Task<bool> AddComplaint (Complaint complaint);

		Task<IEnumerable<Complaint>> GetComplaints();

		Task<bool> RespondToComplaint(ComplaintResponse complaintResponse);

		Task<Complaint> GetComplaint(int id);
    }
}
