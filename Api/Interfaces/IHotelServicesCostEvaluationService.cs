using Api.Configuration;
using System.Collections.Generic;
using Framework.Models;
using System.Threading.Tasks;

namespace Api.Interfaces
{
	public interface IHotelServicesCostEvaluationService
	{
        Task<TransferRequestCostResponse> EvaluateTransferRequestCost(double fromLat, double fromLng, double toLat, double toLng);
        string GetShowMapAreasUrl();
        Task<List<MapSquareArea>> GetMapSquareAreasPolygons();
		Task<bool> ClearMapSquareAreasPolygons();
        Task SaveMapSquareAreas(List<MapSquareArea> mapSquareAreas);
		Task<string> GetMapAreasCost(string areaA,string areaB);
		Task SaveMapAreasCost(MapAreasCostItem mapAreasCost);
        Dictionary<string, MapSquareAreaConfiguration> GetTransferRequestSquareBasedMapSettings();
    }
}

