using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Api.Services.HotelServices
{
    public class HotelServicesCostEvaluationService : IHotelServicesCostEvaluationService
    {
        private ILogger<HotelServicesCostEvaluationService> Logger { get; set; }
        private ApiConfiguration ApiConfiguration { get; set; }

        public HotelServicesCostEvaluationService(ILogger<HotelServicesCostEvaluationService> logger, IOptionsSnapshot<ApiConfiguration> apiConfiguration)
        {
            this.Logger = logger;
            this.ApiConfiguration = apiConfiguration.Value;
        }

        public TransferRequestCostResponse EvaluateTransferRequestCost(double fromLat, double fromLng, double toLat, double toLng)
        {
            Dictionary<string, Dictionary<string, MapCircleArea>> mapAreas = this.ApiConfiguration.Settings.CostEvaluationSettings.TransferRequestMapSettings;

            string fromArea = GetAreaForPoint(fromLat, fromLng, mapAreas);
            string toArea = GetAreaForPoint(toLat, toLng, mapAreas);
            if (!string.IsNullOrEmpty(fromArea) && !string.IsNullOrEmpty(toArea))
            {

            }

            return new TransferRequestCostResponse();
        }

        public string GetShowMapAreasUrl()
        {
            Dictionary<string, Dictionary<string, MapCircleArea>> mapAreas = this.ApiConfiguration.Settings.CostEvaluationSettings.TransferRequestMapSettings;

            List<string> urlCirlces = new List<string>();
            foreach(string area in mapAreas.Keys)
            {
                Dictionary<string, MapCircleArea> circles = mapAreas[area];
                foreach(string circleName in circles.Keys)
                {
                    MapCircleArea maparea = circles[circleName];
                    urlCirlces.Add($"[{maparea.Radius*1000},{maparea.Lat},{maparea.Lng},{"\"#AAAAAA\""},{"\"#000000\""},0.4]");
                }
            }

            string mapsUrl = $"[{string.Join(",", urlCirlces)}]";

            return $"https://www.mapdevelopers.com/draw-circle-tool.php?circles={System.Net.WebUtility.UrlEncode(mapsUrl)}";
        }

        private string GetAreaForPoint(double PointLat, double PointLng, Dictionary<string, Dictionary<string, MapCircleArea>> mapAreas)
        {
            string mapAreaResult = null;

            Parallel.ForEach(mapAreas.Keys, (areaName, mapAreasState) =>
            {
                Dictionary<string, MapCircleArea> cyrcles = mapAreas[areaName];
                Parallel.ForEach(mapAreas[areaName].Keys, (circleAreaName, cyrclesState) =>
                {
                    MapCircleArea mapCircleArea = cyrcles[circleAreaName];
                    if (isPointWithinCircle(PointLat, PointLng, mapCircleArea.Lat, mapCircleArea.Lng, mapCircleArea.Radius))
                    {
                        mapAreaResult = areaName;
                        cyrclesState.Break();
                    }
                });

                if (!string.IsNullOrEmpty(mapAreaResult))
                    mapAreasState.Break();
            });

            return mapAreaResult;
        }

        private bool isPointWithinCircle(double pointLat, double pointLng, double circleLat, double circleLng, double circleRadius)
        {
            double distance = GetDistance(pointLat, pointLng, circleLat, circleLng);

            return distance <= circleRadius;
        }

        private double GetDistance(double lat1, double lon1, double lat2, double lon2)
        {
            var R = 6371; // Radius of the earth in km
            var dLat = ToRadians(lat2 - lat1);
            var dLon = ToRadians(lon2 - lon1);
            var a =
                Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            var d = R * c; // Distance in km
            return d;
        }

        private double ToRadians(double deg)
        {
            return deg * (Math.PI / 180);
        }
    }
}

