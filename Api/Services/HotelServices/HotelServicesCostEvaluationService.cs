using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net.WebSockets;
using System.Threading.Tasks;
using Api.Configuration;
using Api.Interfaces;
using Autofac.Features.Indexed;
using Dapper;
using Framework.Common;
using Framework.Interfaces;
using Framework.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using Newtonsoft.Json;

namespace Api.Services.HotelServices
{
    public class HotelServicesCostEvaluationService : MultitenantServiceBase, IHotelServicesCostEvaluationService
    {
        private ILogger<HotelServicesCostEvaluationService> Logger { get; set; }


        private const int totalSquares = 30;
        private const double SquareKMDimstance = 0.5;
        private const double StartingTopLeftCornerLat = 37.501783335397846;
        private const double StartingTopLeftCornerLng = 25.29507303610241;
        private const int ommitSquaresBelowRow = 23;

        public HotelServicesCostEvaluationService(ILogger<HotelServicesCostEvaluationService> logger, IIndex<Enums.Hotel, IConstants> constantsIndex, IIndex<Enums.Hotel, IUrls> urlsIndex, IIndex<Enums.Hotel, ISettings> settingsIndex) : base(constantsIndex, urlsIndex, settingsIndex)
        {
            this.Logger = logger;
        }

        public async Task<TransferRequestCostResponse> EvaluateTransferRequestCost(double fromLat, double fromLng, double toLat, double toLng)
        {
            return await EvaluateTransferRequestCostSquareBased(fromLat, fromLng, toLat, toLng);
        }

        public string GetShowMapAreasUrl()
        {
            return GetShowMapAreasUrlSquareBased();
        }

        public async Task<List<MapSquareArea>> GetMapSquareAreasPolygons()
        {
            List<MapSquareArea> mapSquareAreas = await GetMapSquareAreasFromDataBase();

            if (mapSquareAreas != null)
                return mapSquareAreas;
            else
                return GetStartUpSquares();
        }

        public async Task<bool> ClearMapSquareAreasPolygons()
        {
            return await ClearMapSquareAreasPolygonsFromDatabase();
        }

        public async Task<string> GetMapAreasCost(string areaA, string areaB)
        {
            var transferRequestsMapAreasCostConfiguration = await GetMapAreasCostsFromDatabase();

            if (transferRequestsMapAreasCostConfiguration == null)
                return null;

            //From areaA to areaB
            var fromAreaAtoAreaB = transferRequestsMapAreasCostConfiguration.FirstOrDefault(x => x.From == areaA && x.To == areaB);

            if (fromAreaAtoAreaB != null)
                return fromAreaAtoAreaB.Cost;

            //From areaB to areaA
            var fromAreaBtoAreaA = transferRequestsMapAreasCostConfiguration.FirstOrDefault(x => x.From == areaB && x.To == areaA);

            if (fromAreaBtoAreaA != null)
                return fromAreaBtoAreaA.Cost;

            return null;
        }

        public async Task SaveMapAreasCost(MapAreasCostItem mapAreasCost)
        {
            if (!decimal.TryParse(mapAreasCost.Cost, out var cost))
                throw new InvalidOperationException();

            var existingcosts = await GetMapAreasCostsFromDatabase();
            if (existingcosts == null)
                existingcosts = new List<MapAreasCostItem>();

            //Update fromAreaAtoAreaB
            if (existingcosts.FirstOrDefault(x => x.From == mapAreasCost.From && x.To == mapAreasCost.To) is MapAreasCostItem fromAreaAtoAreaB)
            {
                fromAreaAtoAreaB.Cost = mapAreasCost.Cost;
            }
            //Update fromAreaBtoAreaA
            else if (existingcosts.FirstOrDefault(x => x.From == mapAreasCost.To && x.To == mapAreasCost.From) is MapAreasCostItem fromAreaBtoAreaA)
            {
                fromAreaBtoAreaA.Cost = mapAreasCost.Cost;
            }
            else
            {
                //Add
                existingcosts.Add(mapAreasCost);
            }

            await SaveMapAreasCostsToDatabase(existingcosts);
        }

        public Dictionary<string,MapSquareAreaConfiguration> GetTransferRequestSquareBasedMapSettings()
        {
            return this.GetApiConfiguration().Settings.CostEvaluationSettings.TransferRequestSquareBasedMapSettings;
        }

        #region Circles Based Implementation

        public TransferRequestCostResponse EvaluateTransferRequestCostCirclesBased(double fromLat, double fromLng, double toLat, double toLng)
        {
            Dictionary<string, Dictionary<string, MapCircleArea>> mapAreas = this.GetApiConfiguration().Settings.CostEvaluationSettings.TransferRequestCirclesBasedMapSettings;

            string fromArea = GetAreaForPoint(fromLat, fromLng, mapAreas);
            string toArea = GetAreaForPoint(toLat, toLng, mapAreas);
            if (!string.IsNullOrEmpty(fromArea) && !string.IsNullOrEmpty(toArea))
            {

            }

            return new TransferRequestCostResponse();
        }

        private string GetShowMapAreasUrlCirclesBased()
        {
            Dictionary<string, Dictionary<string, MapCircleArea>> mapAreas = this.GetApiConfiguration().Settings.CostEvaluationSettings.TransferRequestCirclesBasedMapSettings;

            List<string> urlCirlces = new List<string>();
            foreach (string area in mapAreas.Keys)
            {
                Dictionary<string, MapCircleArea> circles = mapAreas[area];
                foreach (string circleName in circles.Keys)
                {
                    MapCircleArea maparea = circles[circleName];
                    urlCirlces.Add($"[{maparea.Radius * 1000},{maparea.Lat},{maparea.Lng},{"\"#AAAAAA\""},{"\"#000000\""},0.4]");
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

        #endregion

        #region Squares Based Implementation

        public async Task<TransferRequestCostResponse> EvaluateTransferRequestCostSquareBased(double fromLat, double fromLng, double toLat, double toLng)
        {
            List<MapSquareArea> mapSquareAreas = await GetMapSquareAreasPolygons();
            List<MapAreasCostItem> mapAreaCosts = await GetMapAreasCosts();

            MapSquareArea fromMapSquareArea = null;
            MapSquareArea toMapSquareArea = null;

            fromMapSquareArea = GetMapSquareAreaForPoint(fromLat, fromLng, mapSquareAreas);
            toMapSquareArea = GetMapSquareAreaForPoint(toLat, toLng, mapSquareAreas);

            if (fromMapSquareArea?.Area != null && toMapSquareArea?.Area != null)
            {
                string cost = null;
                cost = mapAreaCosts.FirstOrDefault(a => a.From == fromMapSquareArea.Area && a.To == toMapSquareArea.Area)?.Cost;
                if (!string.IsNullOrEmpty(cost))
                    return new TransferRequestCostResponse { FromArea = fromMapSquareArea.Area, ToArea = toMapSquareArea.Area, Cost = cost };

                cost = mapAreaCosts.FirstOrDefault(a => a.From == toMapSquareArea.Area && a.To == fromMapSquareArea.Area)?.Cost;
                if (!string.IsNullOrEmpty(cost))
                    return new TransferRequestCostResponse { FromArea = fromMapSquareArea.Area, ToArea = toMapSquareArea.Area, Cost = cost };
            }

            return new TransferRequestCostResponse { };
        }

        private string GetShowMapAreasUrlSquareBased()
        {
            List<MapSquareArea> mapSquareAreas = GetStartUpSquares();

            List<string> polygons = new List<string>();

            foreach (MapSquareArea mapSquareArea in mapSquareAreas)
            {
                string polygonPoints =
                    $"[{mapSquareArea.TopLeftCornerLat},{mapSquareArea.TopLeftCornerLng}]," +
                    $"[{mapSquareArea.TopRightCornerLat},{mapSquareArea.TopRightCornerLng}]," +
                    $"[{mapSquareArea.BottomRightCornerLat},{mapSquareArea.BottomRightCornerLng}]," +
                    $"[{mapSquareArea.BottomLeftCornerLat},{mapSquareArea.BottomLeftCornerLng}]," +
                    $"[{mapSquareArea.TopLeftCornerLat},{mapSquareArea.TopLeftCornerLng}]";

                string polygon = $"[[{polygonPoints}],{"\"#AAAAAA\""},{"\"#000000\""},0.4]";
                polygons.Add(polygon);
            }

            string finalUrl = $"https://www.mapdevelopers.com/area_finder.php?polygons=[{System.Net.WebUtility.UrlEncode(string.Join(',', polygons))}]";

            return finalUrl;
        }

        private MapSquareArea GetMapSquareAreaForPoint(double pointLat, double pointLng, List<MapSquareArea> mapSquareAreas)
        {
            MapSquareArea matchedMapSquareArea = null;

            Parallel.ForEach(mapSquareAreas, (mapSquareArea, state) =>
            {
                if (IsPointContainedMapSquareArea(pointLat, pointLng, mapSquareArea))
                {
                    matchedMapSquareArea = mapSquareArea;
                    state.Break();
                }
            });

            return matchedMapSquareArea;
        }

        private bool IsPointContainedMapSquareArea(double pointLat, double pointLng, MapSquareArea mapSquareArea)
        {
            List<Coordinate> squareCoordinates = new List<Coordinate>();

            squareCoordinates.Add(new Coordinate
            {
                X = mapSquareArea.TopLeftCornerLat,
                Y = mapSquareArea.TopLeftCornerLng
            });

            squareCoordinates.Add(new Coordinate
            {
                X = mapSquareArea.TopRightCornerLat,
                Y = mapSquareArea.TopRightCornerLng
            });

            squareCoordinates.Add(new Coordinate
            {
                X = mapSquareArea.BottomRightCornerLat,
                Y = mapSquareArea.BottomRightCornerLng
            });

            squareCoordinates.Add(new Coordinate
            {
                X = mapSquareArea.BottomLeftCornerLat,
                Y = mapSquareArea.BottomLeftCornerLng
            });

            squareCoordinates.Add(new Coordinate
            {
                X = mapSquareArea.TopLeftCornerLat,
                Y = mapSquareArea.TopLeftCornerLng
            });

            GeometryFactory geometryFactory = new GeometryFactory();
            var poly = geometryFactory.CreatePolygon(squareCoordinates.ToArray());

            var locator = new NetTopologySuite.Algorithm.Locate.IndexedPointInAreaLocator(poly);
            var location = locator.Locate(new Coordinate(pointLat, pointLng));

            if (location == NetTopologySuite.Geometries.Location.Interior)
                return true;
            else
                return false;
        }

        private List<MapSquareArea> GetStartUpSquares()
        {
            List<MapSquareArea> squares = new List<MapSquareArea>();

            MapSquareArea runningRowSquare = GetStartingSquare();

            squares.Add(runningRowSquare);

            int squareDimentions = totalSquares;

            for (int i = 0; i <= squareDimentions - 1; i++)
            {
                MapSquareArea runningColumnSquare = runningRowSquare;
                //Rows loop
                for (int j = 0; j < squareDimentions - 1; j++)
                {
                    MapSquareArea nextColumnSquare = GetNextColumnSquare(runningColumnSquare);
                    squares.Add(nextColumnSquare);
                    runningColumnSquare = MapSquareArea.Clone(nextColumnSquare);
                }

                if (i + 1 >= ommitSquaresBelowRow)
                    break;

                if (i != squareDimentions - 1)
                {
                    MapSquareArea nextRowSquare = GetNextRowSquare(runningRowSquare);
                    squares.Add(nextRowSquare);
                    runningRowSquare = MapSquareArea.Clone(nextRowSquare);
                }
            }

            return squares;
        }

        private MapSquareArea GetStartingSquare()
        {
            MapSquareArea startingSquareArea = new MapSquareArea
            {
                X = 0,
                Y = 0,
                TopLeftCornerLat = StartingTopLeftCornerLat,
                TopLeftCornerLng = StartingTopLeftCornerLng
            };

            MapSquareCorner topRightCorner = GetPoint(startingSquareArea.TopLeftCornerLat, startingSquareArea.TopLeftCornerLng, 90, SquareKMDimstance);
            MapSquareCorner bottomRightCorner = GetPoint(topRightCorner.CornerLat, topRightCorner.CornerLng, 180, SquareKMDimstance);
            MapSquareCorner bottomLeftCorner = GetPoint(bottomRightCorner.CornerLat, bottomRightCorner.CornerLng, 270, SquareKMDimstance);

            startingSquareArea.TopRightCornerLat = topRightCorner.CornerLat;
            startingSquareArea.TopRightCornerLng = topRightCorner.CornerLng;

            startingSquareArea.BottomRightCornerLat = bottomRightCorner.CornerLat;
            startingSquareArea.BottomRightCornerLng = bottomRightCorner.CornerLng;

            startingSquareArea.BottomLeftCornerLat = bottomLeftCorner.CornerLat;
            startingSquareArea.BottomLeftCornerLng = bottomLeftCorner.CornerLng;

            return startingSquareArea;
        }

        private MapSquareArea GetNextColumnSquare(MapSquareArea mapSquareArea)
        {
            MapSquareCorner nextTopLeftCorner = new MapSquareCorner { CornerLat = mapSquareArea.TopRightCornerLat, CornerLng = mapSquareArea.TopRightCornerLng };
            MapSquareCorner nextTopRightCorner = GetPoint(nextTopLeftCorner.CornerLat, nextTopLeftCorner.CornerLng, 90, SquareKMDimstance);
            MapSquareCorner nextBottomRightCorner = GetPoint(nextTopRightCorner.CornerLat, nextTopRightCorner.CornerLng, 180, SquareKMDimstance);
            MapSquareCorner nextBottomLeftCorner = new MapSquareCorner { CornerLat = mapSquareArea.BottomRightCornerLat, CornerLng = mapSquareArea.BottomRightCornerLng };

            return new MapSquareArea
            {

                X = mapSquareArea.X,

                Y = mapSquareArea.Y + 1,

                TopLeftCornerLat = nextTopLeftCorner.CornerLat,
                TopLeftCornerLng = nextTopLeftCorner.CornerLng,

                TopRightCornerLat = nextTopRightCorner.CornerLat,
                TopRightCornerLng = nextTopRightCorner.CornerLng,

                BottomRightCornerLat = nextBottomRightCorner.CornerLat,
                BottomRightCornerLng = nextBottomRightCorner.CornerLng,

                BottomLeftCornerLat = nextBottomLeftCorner.CornerLat,
                BottomLeftCornerLng = nextBottomLeftCorner.CornerLng,
            };
        }

        private MapSquareArea GetNextRowSquare(MapSquareArea mapSquareArea)
        {
            MapSquareCorner nextTopLeftCorner = new MapSquareCorner { CornerLat = mapSquareArea.BottomLeftCornerLat, CornerLng = mapSquareArea.BottomLeftCornerLng };
            MapSquareCorner nextTopRightCorner = new MapSquareCorner { CornerLat = mapSquareArea.BottomRightCornerLat, CornerLng = mapSquareArea.BottomRightCornerLng };
            MapSquareCorner nextBottomRightCorner = GetPoint(nextTopRightCorner.CornerLat, nextTopRightCorner.CornerLng, 180, SquareKMDimstance);
            MapSquareCorner nextBottomLeftCorner = GetPoint(nextBottomRightCorner.CornerLat, nextBottomRightCorner.CornerLng, 270, SquareKMDimstance);

            return new MapSquareArea
            {
                X = mapSquareArea.X + 1,

                Y = mapSquareArea.Y,

                TopLeftCornerLat = nextTopLeftCorner.CornerLat,
                TopLeftCornerLng = nextTopLeftCorner.CornerLng,

                TopRightCornerLat = nextTopRightCorner.CornerLat,
                TopRightCornerLng = nextTopRightCorner.CornerLng,

                BottomRightCornerLat = nextBottomRightCorner.CornerLat,
                BottomRightCornerLng = nextBottomRightCorner.CornerLng,

                BottomLeftCornerLat = nextBottomLeftCorner.CornerLat,
                BottomLeftCornerLng = nextBottomLeftCorner.CornerLng
            };
        }

        //https://stackoverflow.com/questions/31077661/get-latitude-longitude-after-x-kilometer-on-google-map-without-destination
        private MapSquareCorner GetPoint(double startLat, double startLng, double bearing, double dist)
        {
            dist = dist / 6371;
            bearing = ToRadians(bearing);

            double lat1 = ToRadians(startLat), lon1 = ToRadians(startLng);
            double lat2 = Math.Asin(Math.Sin(lat1) * Math.Cos(dist) +
                                    Math.Cos(lat1) * Math.Sin(dist) * Math.Cos(bearing));
            double lon2 = lon1 + Math.Atan2(Math.Sin(bearing) * Math.Sin(dist) *
                                            Math.Cos(lat1),
                                            Math.Cos(dist) - Math.Sin(lat1) *
                                            Math.Sin(lat2));

            return new MapSquareCorner { CornerLat = ToDegrees(lat2), CornerLng = ToDegrees(lon2) };
        }

        public static double ToDegrees(double radians)
        {
            double degrees = (180 / Math.PI) * radians;
            return (degrees);
        }

        #endregion

        public async Task SaveMapSquareAreas(List<MapSquareArea> mapSquareAreas)
        {
            await SaveMapSquareAreasToDatabase(mapSquareAreas);
        }

        private async Task SaveMapSquareAreasToDatabase(List<MapSquareArea> mapSquareAreas)
        {
            using (SqlConnection connection = new SqlConnection(this.GetApiConfiguration().Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.ExecuteAsync("Update Data " + "SET Value = @Value" + " WHERE DataType = @DataType",
                        new
                        {
                            @DataType = "MapSquareAreas",
                            @Value = JsonConvert.SerializeObject(mapSquareAreas)
                        });
            }
        }

        private async Task<List<MapSquareArea>> GetMapSquareAreasFromDataBase()
        {
            List<MapSquareArea> mapSquareAreas;

            using (SqlConnection connection = new SqlConnection(this.GetApiConfiguration().Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement = @"Select Value from Data WHERE DataType = 'MapSquareAreas';";

                string mapSquareAreasJson = await connection.QueryFirstOrDefaultAsync<string>(sqlStatement);
                if (string.IsNullOrEmpty(mapSquareAreasJson))
                    return null;

                mapSquareAreas = Newtonsoft.Json.JsonConvert.DeserializeObject<List<MapSquareArea>>(mapSquareAreasJson);
            }

            return mapSquareAreas;
        }

        private async Task<bool> ClearMapSquareAreasPolygonsFromDatabase()
        {
            using (SqlConnection connection = new SqlConnection(this.GetApiConfiguration().Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement = @"Update Data set Value = NULL WHERE DataType = 'MapSquareAreas';";

                int rowsAffected = await connection.ExecuteAsync(sqlStatement);
                if (rowsAffected == 0)
                    return false;
                else
                    return true;
            }
        }

        private async Task<List<MapAreasCostItem>> GetMapAreasCosts()
        {
            //TODO: Add Cache!!
            return await GetMapAreasCostsFromDatabase();
        }

        private async Task<List<MapAreasCostItem>> GetMapAreasCostsFromDatabase()
        {
            List<MapAreasCostItem> transferRequestMapAreasCostConfigurationItems;

            using (SqlConnection connection = new SqlConnection(this.GetApiConfiguration().Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.OpenAsync();

                string sqlStatement = @"Select Value from Data WHERE DataType = 'MapAreasCosts';";

                string mapSquareAreasJson = await connection.QueryFirstOrDefaultAsync<string>(sqlStatement);
                if (string.IsNullOrEmpty(mapSquareAreasJson))
                    return null;

                transferRequestMapAreasCostConfigurationItems = Newtonsoft.Json.JsonConvert.DeserializeObject<List<MapAreasCostItem>>(mapSquareAreasJson);
            }

            return transferRequestMapAreasCostConfigurationItems;
        }

        public async Task SaveMapAreasCostsToDatabase(List<MapAreasCostItem> mapSquareAreas)
        {
            using (SqlConnection connection = new SqlConnection(this.GetApiConfiguration().Settings.ConnectionStrings.RTHotelConnectionString))
            {
                await connection.ExecuteAsync("Update Data " + "SET Value = @Value" + " WHERE DataType = @DataType",
                        new
                        {
                            @DataType = "MapAreasCosts",
                            @Value = JsonConvert.SerializeObject(mapSquareAreas)
                        });
            }
        }
    }
}

