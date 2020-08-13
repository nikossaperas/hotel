using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IImageService
	{
		byte[] GetImage(string imagePath, int? width = null, int? height = null);
	}
}
