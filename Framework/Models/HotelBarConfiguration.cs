namespace Framework.Models
{
	public class HotelBarConfiguration
	{		
		public int BarOpeningHour {get;set;}

		public int BarOpeningMinutes {get;set;}
		public int BarClosingHour {get;set;}
		public int BarClosingMinutes {get;set;}

		public HotelBarConfiguration Clone()
		{
		   return new HotelBarConfiguration{BarOpeningHour = this.BarOpeningHour, BarOpeningMinutes = this.BarOpeningMinutes, BarClosingHour = this.BarClosingHour, BarClosingMinutes = this.BarClosingMinutes };
		}
	}
}
