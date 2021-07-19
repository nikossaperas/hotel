using System.Collections.Generic;

namespace Framework.Models
{
	public class SunbedConfiguration
	{
		public int Id {get;set;}
		public string Number{get;set;}
		public bool IsReservable {get;set;}
	}

	public class SunbedsConfiguration
	{
		public int MaxSunbedReservationsPerDay {get;set;}
		public List<SunbedConfiguration> Sunbeds{get;set;}
		public Dictionary<int,string> SunbedRequestTimeIntervals {get;set;}
	}
}
