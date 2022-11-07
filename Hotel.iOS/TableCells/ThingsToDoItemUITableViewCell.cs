using Hotel.iOS.Helpers;
using System;
using UIKit;
using Framework.Common;

namespace Hotel.iOS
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
									this.ThingsToDoItemTitleUILabel.Text = iOSConstants.Rizes4TitleHtml;
									this.ThingsToDoItemUILabel.Text = iOSConstants.Rizes4Html;
									this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkDarkAttributedText("More", "https://www.facebook.com/rizes.mykonos/");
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
									this.ThingsToDoItemTitleUILabel.Text = iOSConstants.Vioma2TitleHtml;
									this.ThingsToDoItemUILabel.Text = iOSConstants.Vioma2Html;
									this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkDarkAttributedText("More", "https://www.mykonosvioma.com/index.html");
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
									this.ThingsToDoItemTitleUILabel.Text = iOSConstants.HorseLand3TitleHtml;
									this.ThingsToDoItemUILabel.Text = iOSConstants.HorseLand3Html;
									this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkDarkAttributedText("More", "https://www.mykonoshorse.com/");
									break;
								}
						}
						break;
					}
				case Enums.ThingsToDo.AroundMykonos:
					{
						switch (row)
						{
							case 4:
								{
									this.ThingsToDoItemTitleUILabel.Text = iOSConstants.AroundMykonos7TitleHtml;
									this.ThingsToDoItemUILabel.Text = iOSConstants.AroundMykonos7Html;
									this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkDarkAttributedText("Sea and Sky", "http://www.seasky.gr");
									break;
								}
						}
						break;
					}
                case Enums.ThingsToDo.Cruises:
                    {
                        switch (row)
                        {
                            case 1:
                                {
                                    this.ThingsToDoItemTitleUILabel.Text = iOSConstants.CruisesMykonos2TitleHtml;
                                    this.ThingsToDoItemUILabel.Text = iOSConstants.CruisesMykonos2Html;
                                    this.MoreLinkUITextView.AttributedText = UIHelpers.GetHTMLHyperLinkDarkAttributedText("More", "https://www.mykonoscruise.eu");
                                    break;
                                }
                        }
                        break;
                    }
            }
		}
	}
}