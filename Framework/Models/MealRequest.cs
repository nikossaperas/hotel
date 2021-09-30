using Framework.Interfaces;
using System.Collections.Generic;
using Framework.Common;
using Framework.Models.Attributes;

namespace Framework.Models
{
	[ServiceRequestRoleHandler(new[] { Enums.Role.PartnersAdministrator,Enums.Role.Chef })]
	public class MealRequest : IRequestModel
	{
		public MealRequest()
		{

		}

		public string Key { get; set; }
		public string Id { get; set; }
		public string InstallationId { get; set; }
		public long RequestTime { get; set; }
		public bool HaveOnRoom { get; set; }
		public bool HaveOnRestaurant { get; set; }
		public Dictionary<string, MealRequestBasketItem> BasketItems { get; set; }
		public Enums.MealRequestStatus Status { get; set; }
		public string Notes { get; set; }
		public string Total { get; set; }
		public string RoomNumber { get; set; }
		public string ReservationCode { get; set; }
		public string UserIdentifier { get; set; }
		public string Payment3DSecureRedirectUrl { get; set; } = "";
		public string PaymentMethod { get;set; }

	}

	public class MealRequestBasketItem
	{
		public string Id { get; set; }
		public string Title { get; set; }
		public string Price { get; set; }
		public int Quantity { get; set; }
		public string Notes { get; set; }
	}
}
