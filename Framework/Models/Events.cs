namespace Framework.Models
{
	public class Events
	{
		public Event[] EventList { get; set; }
	}

	public class Event
	{
		public int Id { get; set; }
		public string Type { get; set; }
		public string Date { get; set; }
		public string Description { get; set; }
		public string Title { get; set; }
		public string Text { get; set; }
		public string ImageName { get; set; }
	}
}
