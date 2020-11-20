using IlianthosHouses.Helpers;
using System;
using UIKit;

namespace IlianthosHouses
{
	public partial class ThingsToDoItemSimpleUITableViewCell : UITableViewCell
	{
		public ThingsToDoItemSimpleUITableViewCell(IntPtr handle) : base(handle)
		{
		}

		public void UpdateContent(Enums.ThingsToDo thingsToDoItem, int row)
		{
			switch (thingsToDoItem)
			{
				case Enums.ThingsToDo.Rizes:
					{
						switch (row)
						{
							case 0:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.Rizes1TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.Rizes1Html;
									break;
								}
							case 1:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.Rizes2TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.Rizes2Html;
									break;
								}
							case 2:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.Rizes3TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.Rizes3Html;
									break;
								}
						}
						break;
					}
				case Enums.ThingsToDo.Vioma:
					{
						switch (row)
						{
							case 0:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.Vioma1TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.Vioma1Html;
									break;
								}
						}
						break;
					}
				case Enums.ThingsToDo.HorseLand:
					{
						switch (row)
						{
							case 0:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.HorseLand1TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.HorseLand1Html;
									break;
								}
							case 1:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.HorseLand2TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.HorseLand2Html;
									break;
								}
						}
						break;
					}
				case Enums.ThingsToDo.AroundMykonos:
					{
						switch (row)
						{
							case 0:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.AroundMykonos1TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.AroundMykonos1Html;
									break;
								}
							case 1:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.AroundMykonos2TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.AroundMykonos2Html;
									break;
								}
							case 2:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.AroundMykonos3TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.AroundMykonos3Html;
									break;
								}
							case 3:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.AroundMykonos4TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.AroundMykonos4Html;
									break;
								}
							case 4:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.AroundMykonos5TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.AroundMykonos5Html;
									break;
								}
							case 5:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = Constants.AroundMykonos6TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = Constants.AroundMykonos6Html;
									break;
								}
						}
						break;
					}
			}
		}
	}
}