namespace Api.Interfaces
{
	public interface IImageService
	{
		byte[] GetImage(string imagePath, int? width = null, int? height = null);
	}
}
