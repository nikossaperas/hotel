using System;
using UIKit;
using Hotel.iOS.Interfaces;

namespace Hotel.iOS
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

        public virtual void DisposeCell()
        {

        }
	}
}