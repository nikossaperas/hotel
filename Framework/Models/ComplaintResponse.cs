using System;

namespace Framework.Models
{
	public class ComplaintResponse
	{
		public string Reply { get; set; }

		public DateTime RepliedAt { get; set; }

		public int ComplaintId { get; set; }

		public string Status { get; set; }
	}
}
