using System;
using Android.Runtime;
using Android.Views;
using AndroidX.AppCompat.Widget;
using AndroidX.RecyclerView.Widget;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.ViewHolders
{
    public abstract class CommonViewHolder: RecyclerView.ViewHolder
    {
        public AppCompatImageView Image { get; private set; }

        public abstract int getImageId();

        public CommonViewHolder(View itemView) : base(itemView)
        {
            Image = itemView.FindViewById<AppCompatImageView>(getImageId());
        }

        public CommonViewHolder(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }
	}
}