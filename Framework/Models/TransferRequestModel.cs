using Framework.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Framework.Models
{
	public class TransferRequestModel : IRequestModel
	{
		public string Key { get; set; }

		public long RequestTime { get; set; }
	}
}
