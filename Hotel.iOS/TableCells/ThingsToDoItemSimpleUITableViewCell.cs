using Hotel.iOS.Helpers;
using System;
using UIKit;
using Framework.Common;

namespace Hotel.iOS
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
									this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.Rizes1TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.Rizes1Html;
									break;
								}
							case 1:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.Rizes2TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.Rizes2Html;
									break;
								}
							case 2:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.Rizes3TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.Rizes3Html;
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
									this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.Vioma1TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.Vioma1Html;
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
									this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.HorseLand1TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.HorseLand1Html;
									break;
								}
							case 1:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.HorseLand2TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.HorseLand2Html;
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
									this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.AroundMykonos1TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.AroundMykonos1Html;
									break;
								}
							case 1:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.AroundMykonos4TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.AroundMykonos4Html;
									break;
								}
							case 2:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.AroundMykonos5TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.AroundMykonos5Html;
									break;
								}
							case 3:
								{
									this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.AroundMykonos6TitleHtml;
									this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.AroundMykonos6Html;
									break;
								}
						}
						break;
					}
                case Enums.ThingsToDo.Cruises:
                    {
                        switch (row)
                        {
                            case 0:
                                {
                                    this.ThingsToDoItemSimpleTitleUILabel.Text = iOSConstants.CruisesMykonos1TitleHtml;
                                    this.ThingsToDoItemSimpleUILabel.Text = iOSConstants.CruisesMykonos1Html;
                                    break;
                                }                         
                        }
                        break;
                    }
            }
		}
	}
}