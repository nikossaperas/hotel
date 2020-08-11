namespace Framework.Models
{
	public class Events
	{
		public Event[] EventList { get; set; }
	}

	public class Event
	{
		public string Id { get; set; }
		public string Title { get; set; }
		public string Date { get; set; }
		public string Description { get; set; }
	}
}
