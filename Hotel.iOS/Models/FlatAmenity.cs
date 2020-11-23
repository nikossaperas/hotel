using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Foundation;
using UIKit;

namespace IlianthosHouses.Models
{
	public enum FlatAmenityType
	{
		GroupHeader,
		GroupItem
	}

	public class FlatAmenity
	{
		public FlatAmenityType Type { get; set; }
		public string Title { get; set; }
		public string Text { get; set; }
	}
}