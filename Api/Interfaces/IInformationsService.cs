using Framework.Models;
using System.Collections.Generic;

namespace Api.Interfaces
{
	public interface IInformationService
	{
		List<InformationItem> GetMuseumItems();
		List<InformationItem> GetRestaurantItems();
		List<InformationItem> GetSouvenirItems();
		List<InformationItem> GetTransportationItems();
		void Start();
	}
}
