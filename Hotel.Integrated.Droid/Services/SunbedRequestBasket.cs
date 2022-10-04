using Framework.Models;
using Hotel.Integrated.Droid.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using Framework.Common;
using Hotel.Integrated.Droid.Helpers;
using Newtonsoft.Json;

namespace Hotel.Integrated.Droid.Services
{
	public class SunbedRequestBasket : ISunbedRequestBasket
	{
		private List<SunbedRequest> Basket { get; set; }
		private bool TomorowSelected {get; set; }
		private Subject<SunbedRequest> NotificationsSubject { get; set; }
		public IObservable<SunbedRequest> Notifications { get; }
		private SunbedsConfiguration SunbedsConfiguration {get;set; }
		
		public SunbedRequestBasket()
		{
			this.Basket = new List<SunbedRequest>();
			this.TomorowSelected = true;
			this.NotificationsSubject = new Subject<SunbedRequest>();
			this.Notifications = NotificationsSubject
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.AsObservable();

		    string hotelConfigurationModelJson = ServicesProvider.Cache.Get(Enums.CacheItem.HotelConfiguration.ToString());

			if (string.IsNullOrEmpty(hotelConfigurationModelJson))
				return;

			HotelConfiguration hotelConfiguration = JsonConvert.DeserializeObject<HotelConfiguration>(hotelConfigurationModelJson);
			this.SunbedsConfiguration = hotelConfiguration.SunbedsConfiguration;
		}

		public void AddSunbedRequest(SunbedRequest sunbedRequest)
		{
			if (sunbedRequest != null)
			{
				string day = (this.TomorowSelected?DroidUtils.GetTomorrowUnixTimeMilliseconds():DroidUtils.GetTodayUnixTimeMilliseconds()).ToString();				
				var existingSunbedRequest = this.Basket.FirstOrDefault(r =>r.Day == day && r.SunbedNumber == sunbedRequest.SunbedNumber && r.TimeInterval == sunbedRequest.TimeInterval);
				if (existingSunbedRequest == null)
				{
					sunbedRequest.Day = day;
					this.Basket.Add(sunbedRequest);
				}
			}
			else
			{
				this.NotificationsSubject.OnNext(null);
			}
		}

		public bool SunbedsResrvationsLimitReached()
		{
			return this.Basket.Count == this.SunbedsConfiguration.MaxSunbedReservationsPerDay;
		}

		public List<SunbedRequest> GetSunbedRequests()
		{
			return this.Basket.Select(sr => sr.Clone()).ToList();
		}

		public int GetSunbedRequestsCount()
		{
			return this.Basket.Count();
		}

		public void SetTomorrowSelected(bool todaySelected)
		{
			this.TomorowSelected = todaySelected;
		}

		public bool GetTomorrowSelected()
		{
			return this.TomorowSelected;
		}

		public void RemoveSunbedRequest(SunbedRequest sunbedRequest)
		{
			var existingSunbedRequest = this.Basket.FirstOrDefault(r => r.SunbedNumber == sunbedRequest.SunbedNumber && r.TimeInterval == sunbedRequest.TimeInterval);
			if (existingSunbedRequest != null)
			{
				this.Basket.Remove(existingSunbedRequest);
			}
		}

		public void ClearBasket()
		{
			this.Basket.Clear();			
		}
	}
}