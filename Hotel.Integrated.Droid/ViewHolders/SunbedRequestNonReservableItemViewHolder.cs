using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Resource = Hotel.Integrated.Droid.Resource;


namespace Hotel.Integrated.Droid.ViewHolders
{
	public class SunbedRequestNonReservableItemViewHolder : RecyclerView.ViewHolder
	{
		public TextView SunbedNumberTextView { get; private set; }

		public SunbedRequestNonReservableItemViewHolder(View itemView) : base(itemView)
		{
			this.SunbedNumberTextView = itemView.FindViewById<TextView>(Resource.Id.holder_sunbed_request_non_reservbable_item_sunbedNumber_textview);
		}
	}
}