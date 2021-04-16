using System;
using Framework.Models;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS
{
	public partial class BreakfastRequestBasketItemTableViewCell : AbstractTableViewCell
	{
		private IOnClickListener ClickListener { get; set; }

		public BreakfastRequestBasketItemTableViewCell(IntPtr handle) : base(handle)
		{
		}

		public void MakeLayout()
		{
			//TODO: Make the Buttons round
		}

		public void UpdateContent(BreakfastMenuItemFlatModel item)
		{

		}

		public override void BindSubscriptions()
        {

        }

		public override void DisposeSubscriptions()
        {

        }

		public void SetClickListener(IOnClickListener clickListener)
        {
			this.ClickListener = this.ClickListener ?? clickListener;
		}
	}
}
