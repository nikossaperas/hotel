using Android.Graphics;
using Android.Views;
using AndroidX.RecyclerView.Widget;

namespace Hotel.Integrated.Droid.Helpers
{
	public class MarginItemDecoration : RecyclerView.ItemDecoration
	{
		private int SpaceHeight { get; set; }

		public MarginItemDecoration(int spaceHeight)
		{
			this.SpaceHeight = spaceHeight;
		}

		public override void GetItemOffsets(Rect outRect, View view, RecyclerView parent, RecyclerView.State state)
		{
			outRect.Bottom = this.SpaceHeight;
			outRect.Left = this.SpaceHeight;
			outRect.Right = this.SpaceHeight;

			// Add top margin only for the first item to avoid double space between items
			if (parent.GetChildAdapterPosition(view) == 0)
			{
				outRect.Top = this.SpaceHeight;
			}
		}
	}
}