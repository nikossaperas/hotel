using Framework.Common;

namespace Framework.Models
{
	public class ThingsToDoSingleItem
	{
		private string Title { get; set; }
		private Enums.ThingsToDo Type { get; set; }
		private string ImageName { get; set; }

		public ThingsToDoSingleItem(string title, Enums.ThingsToDo type, string imageName)
		{
			this.Title = title;
			this.Type = type;
			this.ImageName = imageName;
		}

		public string GetTitle()
		{
			return this.Title;
		}

		public Enums.ThingsToDo GetItemType()
		{
			return this.Type;
		}

		public string GetImageName()
		{
			return this.ImageName;
		}
	}
}
