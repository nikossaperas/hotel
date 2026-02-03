using System;
using System.IO;
using System.Threading.Tasks;
using Api.Interfaces;
using Framework.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Framework.Helpers;
using System.Drawing;
using System.Drawing.Imaging;
using ZXing;
using ZXing.QrCode;
using ZXing.Rendering;

namespace Api.Services.Tablet
{
    public class TabletService : ITabletService
    {
        private ILogger<TabletService> Logger { get; set; }
        private IReservationService ReservationService { get; set; }
        private IInMemoryCache<TabletImage> TabletImageCache { get; set; }
        private IWebHostEnvironment WebHostEnvironment { get; set; }
        private IImageService ImageService { get; set; }

        public TabletService(IReservationService reservationService, ILogger<TabletService> logger, IInMemoryCache<TabletImage> tabletImageCache, IWebHostEnvironment webHostEnvironment, IImageService imageService)
        {
            this.ReservationService = reservationService;
            this.Logger = logger;
            this.TabletImageCache = tabletImageCache;
            this.WebHostEnvironment = webHostEnvironment;
            this.ImageService = imageService;
        }

        public async Task<byte[]> GetTabletImage(string roomCode)
        {
            try
            {
                var currentTabletImage = this.TabletImageCache.Get(roomCode);
                if (currentTabletImage == null)
                {
                    this.TabletImageCache.Set(roomCode, new TabletImage { ImageType = "QRCodeImageForRoomCode", RoomCode = roomCode });
                    return await GetQRCodeImageForRoomCode(roomCode);
                }
                else
                {
                    if (currentTabletImage.ImageType == "QRCodeImageForRoomCode")
                    {
                        this.TabletImageCache.Set(roomCode, new TabletImage { ImageType = $"Image_{default(int)}", RoomCode = roomCode });
                        return GetNextImage(default);
                    }
                    else
                    {
                        string currentImageStr = currentTabletImage.ImageType.Replace("Image_", string.Empty);
                        int currentImageIndex = int.Parse(currentImageStr);
                        int nextImageIndex = currentImageIndex + 1;

                        int imagesCount = GetImagesCount();

                        if (nextImageIndex > imagesCount)
                        {
                            this.TabletImageCache.Set(roomCode, new TabletImage { ImageType = "QRCodeImageForRoomCode", RoomCode = roomCode });
                            return await GetQRCodeImageForRoomCode(roomCode);
                        }
                        else
                        {
                            this.TabletImageCache.Set(roomCode, new TabletImage { ImageType = $"Image_{nextImageIndex}", RoomCode = roomCode });
                            return GetNextImage(nextImageIndex);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return GetNextImage(default);
            }
        }

        public async Task<byte[]> GetRoomQRCodeImage(string roomCode)
        {
            return await GetQRCodeImageForRoomCode(roomCode);
        }
        
        private int GetImagesCount()
        {
            string contentRootPath = WebHostEnvironment.ContentRootPath;
            string tabletImagesPath = Path.Combine(contentRootPath, "Images", "Tablet");

            int imagesCount = Directory.GetFiles(tabletImagesPath, "*", SearchOption.AllDirectories).Length;

            return imagesCount;
        }

        private byte[] GetNextImage(int nextIdex)
        {
            string contentRootPath = WebHostEnvironment.ContentRootPath;

            string imagePath = Path.Combine(contentRootPath, "Images", "Tablet", nextIdex.ToString());
            byte[] result = this.ImageService.GetImage(imagePath + ".png");

            return result;
        }

        private int GetRoomNumber(string roomCode)
        {
            //Room Code will be consisted of 3 parts. The first two must be even and will be dived by 2 before evaluated in the Sum.
            //The 3rd part can be even or odd and will not be divided.

            string[] parts = roomCode.Split('-'); //246-24-7 

            //firstPart = parts[0]; //ex 246/2 = 123
            //secondPart = parts[1]; //ex 24/2 = 12 
            //thirdPart = parts[2]; //ex 7
            //Evaluation: 123 + 12 + 7 => Room Number 142

            int roomNumber = default;
            for (int i = 0; i < 3; i++)
            {
                if (i == 0 || i == 1)
                    roomNumber += (int.Parse(parts[i])) / 2;
                else
                    roomNumber += int.Parse(parts[i]);
            }
            
            return roomNumber;
        }
        
        private async Task<byte[]> GetQRCodeImageForRoomCode(string roomCode)
        {
            var roomNumber = this.GetRoomNumber(roomCode);
            
            byte[] image =  GetQRCodeForRoomInfoAsImage(roomNumber);

           return await Task.FromResult(image);
        }

        private byte[] GetQRCodeForRoomInfoAsImage(int roomNumber)
        {
            try
            {
                string contentRootPath = this.WebHostEnvironment.ContentRootPath;
                string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";
                string QRCodesfilepath = pathToQRCodes + $"\\{roomNumber}.png";

                if (!System.IO.File.Exists(QRCodesfilepath))
                {
                    GenerateQRCodeForRoomNumber(roomNumber);
                }

                byte[] imageBytes = System.IO.File.ReadAllBytes(QRCodesfilepath);

                return imageBytes;
            }
            catch (Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return null;
            }
        }
        
        private void GenerateQRCodeForRoomNumber(int roomNumber)
        {
            string contentRootPath = this.WebHostEnvironment.ContentRootPath;
            string pathToQRCodes = contentRootPath + "\\Images\\QRCodes";
            string QRCodesfilepath = pathToQRCodes + $"\\{roomNumber}.png";

            if (System.IO.File.Exists(QRCodesfilepath))
                return;

            QrCodeEncodingOptions options = new QrCodeEncodingOptions
            {
                DisableECI = true,
                CharacterSet = "UTF-8",
                Width = 250,
                Height = 250,
            };

            BarcodeWriterPixelData qr = new BarcodeWriterPixelData { Options = options, Format = BarcodeFormat.QR_CODE };

            string qrCodeUrlText = Utils.GetPlatformSelectorPathForRoomNumber(roomNumber.ToString());

            PixelData pixelData = qr.Write(qrCodeUrlText);

            #warning this does not work on Mac or Linux, it's a windows only solution - Use ImageSharp instead
            //https://stackoverflow.com/questions/63593258/can-not-use-system-drawing-bitmap-on-mac-system-platformnotsupportedexception
            using (Bitmap bitmap = new Bitmap(pixelData.Width, pixelData.Height, PixelFormat.Format32bppRgb))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    // lock the data area for fast access
                    BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
                    try
                    {
                        // we assume that the row stride of the bitmap is aligned to 4 byte multiplied by the width of the image
                        System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                    }
                    finally
                    {
                        bitmap.UnlockBits(bitmapData);
                    }
                    // save to stream as PNG
                    bitmap.Save(ms, ImageFormat.Png);

                    bitmap.Save(QRCodesfilepath, ImageFormat.Png);
                }
            }
        }
    }
}

