using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IImageService
	{
		byte[] GetImage(string imagePath, int? width = null, int? height = null);
		byte[] GetImageWithoutBackground(string imagePath, int? width = null, int? height = null);
		Task CacheImages();
	}
}
