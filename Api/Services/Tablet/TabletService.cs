using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Api.Interfaces;
using Api.Services.Reservations;
using Framework.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;

namespace Api.Services.Tablet
{
	public class TabletService: ITabletService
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
                if(currentTabletImage == null)
                {
                    this.TabletImageCache.Set(roomCode, new TabletImage { ImageType = "QRCodeImageForRoomCode", RoomCode = roomCode });
                    return await GetQRCodeImageForRoomCode(roomCode);
                }
                else
                {
                    if(currentTabletImage.ImageType == "QRCodeImageForRoomCode")
                    {
                        this.TabletImageCache.Set(roomCode, new TabletImage { ImageType = "RandomImageOne", RoomCode = roomCode });
                        return GetRandomImage();
                    }
                    else
                    {
                        if(currentTabletImage.ImageType == "RandomImageOne")
                        {
                            this.TabletImageCache.Set(roomCode, new TabletImage { ImageType = "RandomImageTwo", RoomCode = roomCode });
                            return GetRandomImage();
                        }
                        else if (currentTabletImage.ImageType == "RandomImageTwo")
                        {
                            this.TabletImageCache.Set(roomCode, new TabletImage { ImageType = "RandomImageThree", RoomCode = roomCode });
                            return GetRandomImage();
                        }
                        else if (currentTabletImage.ImageType == "RandomImageThree")
                        {
                            this.TabletImageCache.Set(roomCode, new TabletImage { ImageType = "QRCodeImageForRoomCode", RoomCode = roomCode });
                            return await GetQRCodeImageForRoomCode(roomCode);
                        }
                        else
                        {
                            this.TabletImageCache.Set(roomCode, new TabletImage { ImageType = "QRCodeImageForRoomCode", RoomCode = roomCode });
                            return await GetQRCodeImageForRoomCode(roomCode);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                this.Logger.LogError(ex, ex.Message);
                return GetRandomImage();
            }
        }

        private byte[] GetRandomImage()
        {
            string contentRootPath = WebHostEnvironment.ContentRootPath;
            string tabletImagesPath = Path.Combine(contentRootPath, "Images", "Tablet");
 
            int imagesCount = Directory.GetFiles(tabletImagesPath,"*",SearchOption.AllDirectories).Length;

            Random r = new Random();
            int randomInt = r.Next(0, imagesCount);

            string imagePath = Path.Combine(contentRootPath, "Images", "Tablet", randomInt.ToString());
            byte[] result = this.ImageService.GetImage(imagePath + ".png");

            return result;
        }

        private async Task<byte[]> GetQRCodeImageForRoomCode(string roomCode)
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
                    roomNumber += (int.Parse(parts[i]))/2;
                else
                    roomNumber += int.Parse(parts[i]);
            }

            Reservation currentReservation = (await this.ReservationService.GetCurrentReservationsForRoomNumber(roomNumber.ToString())).FirstOrDefault();

            if (string.IsNullOrEmpty(currentReservation?.ReservationCode))
                throw new InvalidOperationException($"{nameof(TabletService)} - Reservation for room code {roomCode} not found");

            byte[] image = this.ReservationService.GetQRCodeForReservationInfoAsImage(currentReservation?.ReservationCode);

            return image;
        }
    }
}

