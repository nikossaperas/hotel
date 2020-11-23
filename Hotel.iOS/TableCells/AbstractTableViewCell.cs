using System;
using UIKit;

namespace IlianthosHouses
{
    public partial class AbstractTableViewCell : UITableViewCell, IDisposableTableCell
    {
        public AbstractTableViewCell (IntPtr handle) : base (handle)
        {
        }       

        public override void LayoutSubviews()
        {
            base.LayoutSubviews();         
        }          

        public virtual void BindSubscriptions()
        {

        }

		public virtual void DisposeSubscriptions()
        {
	        
        }
	}
}