using IlianthosHouses.Helpers;
using System;
using UIKit;

namespace IlianthosHouses
{
	public partial class ThingsToDoItemUITableViewCell : UITableViewCell
	{
		public ThingsToDoItemUITableViewCell(IntPtr handle) : base(handle)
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
							case 3:
								{
									this.ThingsToDoItemTitleUILabel.Text = Constants.Rizes4TitleHtml;
									this.ThingsToDoItemUILabel.Text = Constants.Rizes4Html;
									this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkAttributedText("More", "https://www.facebook.com/rizes.mykonos/");
									break;
								}
						}
						break;
					}
				case Enums.ThingsToDo.Vioma:
					{
						switch (row)
						{
							case 1:
								{
									this.ThingsToDoItemTitleUILabel.Text = Constants.Vioma2TitleHtml;
									this.ThingsToDoItemUILabel.Text = Constants.Vioma2Html;
									this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkAttributedText("More", "https://www.mykonosvioma.com/index.html");
									break;
								}
						}
						break;
					}
				case Enums.ThingsToDo.HorseLand:
					{
						switch (row)
						{
							case 2:
								{
									this.ThingsToDoItemTitleUILabel.Text = Constants.HorseLand3TitleHtml;
									this.ThingsToDoItemUILabel.Text = Constants.HorseLand3Html;
									this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkAttributedText("More", "https://www.mykonoshorse.com/");
									break;
								}
						}
						break;
					}
				case Enums.ThingsToDo.AroundMykonos:
					{
						switch (row)
						{
							case 6:
								{
									this.ThingsToDoItemTitleUILabel.Text = Constants.AroundMykonos7TitleHtml;
									this.ThingsToDoItemUILabel.Text = Constants.AroundMykonos7Html;
									this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkAttributedText("Sea and Sky", "http://www.seasky.gr");
									break;
								}
						}
						break;
					}
			}
		}
	}
}