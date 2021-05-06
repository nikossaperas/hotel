using Framework.Common;
using Framework.Models;
using Hotel.Droid.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Hotel.Droid.Factories
{
	public static class BreakfastRequestModelFactory
	{
		public static BreakfastRequest FromStatusAndKey(string status, string key)
		{
			BreakfastRequest breakfastRequest = new BreakfastRequest();
			breakfastRequest.Key = key;
			breakfastRequest.Status = (Enums.BasicServiceRequestsStatus)int.Parse(status);

			return breakfastRequest;
		}

		public static BreakfastRequest NewBreakfastRequest(string appcenterInstallationId, string reservationCode, int roomNumber, string userIdentifier,string notes, List<BreakfastMenuItemFlatModel> basketItems)
		{
			BreakfastRequest breakfastRequest = new BreakfastRequest();

			breakfastRequest.Id = Guid.NewGuid().ToString();
			breakfastRequest.InstallationId = appcenterInstallationId;
			breakfastRequest.ReservationCode = reservationCode;
			breakfastRequest.RoomNumber = roomNumber;
			breakfastRequest.UserIdentifier = userIdentifier;
			breakfastRequest.BasketItems = basketItems.Select((val, index) => new { Index = index, Value = val }).ToDictionary(x => "BasketItem_" + x.Index, item => new BreakfastRequestBasketItem
				{
					Id = item.Value.Id,
					Title = item.Value.Title,
					Quantity = item.Value.Quantity					
				});
			breakfastRequest.RequestTime = DroidUtils.GetCurrentUnixTimeInMilliseconds();
			breakfastRequest.Notes = notes;

			return breakfastRequest;
		}
	
		public static BreakfastMenuItemFlatModel BreakfastRequestBasketItemToBreakfastItemFlatModel(BreakfastRequestBasketItem basketItem)
		{
			BreakfastMenuItemFlatModel mealMenuItemFlatModel = new BreakfastMenuItemFlatModel
			{
				Id = basketItem.Id,				
				Quantity = basketItem.Quantity,
				Title = basketItem.Title
			};
			return mealMenuItemFlatModel;
		}
		
	}
}