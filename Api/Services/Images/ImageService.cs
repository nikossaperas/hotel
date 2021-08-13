using Api.Interfaces;
using System.IO;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Processing;
using Microsoft.Extensions.Logging;
using System;

namespace Api.Services.Images
{
	public class ImageService : IImageService
	{
		private ILogger<ImageService> Logger { get; set; }

		public ImageService(ILogger<ImageService> logger)
		{
			this.Logger = logger;
		}

		public byte[] GetImage(string imagePath, int? width = null, int? height = null)
		{
			try
			{
				byte[] photoBytes = File.ReadAllBytes(imagePath);
				MemoryStream inStream = new MemoryStream(photoBytes);
				MemoryStream outStream = new MemoryStream();

				if (width != null && height != null)
				{
					IImageFormat format;
					using (Image image = Image.Load(inStream, out format))
					{
						if ((int)width > (int)height)
						{
							using (Image copy = image.Clone(x => x.Resize(new Size { Width = (int)width, Height = 0 }).BackgroundColor(Color.FromRgb(27, 49, 71))))
							{
								copy.Save(outStream, format);
							}
						}
						else
						{
							using (Image copy = image.Clone(x => x.Resize(new Size { Width = 0, Height = (int)height }).BackgroundColor(Color.FromRgb(27, 49, 71))))
							{
								copy.Save(outStream, format);
							}
						}
					}
				}
				else
				{
					IImageFormat format;
					using (Image image = Image.Load(inStream, out format))
					{
						using (Image copy = image.Clone(x => x.BackgroundColor(Color.FromRgb(27, 49, 71))))
						{
							copy.Save(outStream, format);
						}
					}
				}

				inStream.Dispose();
				return outStream.ToArray();
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}

		public byte[] GetImageWithoutBackground(string imagePath, int? width = null, int? height = null)
		{
			try
			{
				byte[] photoBytes = File.ReadAllBytes(imagePath);
				MemoryStream inStream = new MemoryStream(photoBytes);
				MemoryStream outStream = new MemoryStream();

				if (width != null && height != null)
				{
					IImageFormat format;
					using (Image image = Image.Load(inStream, out format))
					{
						if ((int)width > (int)height)
						{
							using (Image copy = image.Clone(x => x.Resize(new Size { Width = (int)width, Height = 0 })))
							{
								copy.Save(outStream, format);
							}
						}
						else
						{
							using (Image copy = image.Clone(x => x.Resize(new Size { Width = 0, Height = (int)height })))
							{
								copy.Save(outStream, format);
							}
						}
					}
				}
				else
				{
					IImageFormat format;
					using (Image image = Image.Load(inStream, out format))
					{
						using (Image copy = image.Clone(x => x.BackgroundColor(Color.FromRgb(27, 49, 71))))
						{
							copy.Save(outStream, format);
						}
					}
				}

				inStream.Dispose();
				return outStream.ToArray();
			}
			catch (Exception ex)
			{
				this.Logger.LogError(ex, ex.Message);
				throw;
			}
		}
	}
}
