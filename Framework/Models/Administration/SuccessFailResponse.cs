using System.Collections.Generic;

namespace Framework.Models.Administration
{
	public class SuccessFailResponse
	{
		public bool Succeeded { get; set; }

		public List<object> Errors { get; set; }
	}
}
