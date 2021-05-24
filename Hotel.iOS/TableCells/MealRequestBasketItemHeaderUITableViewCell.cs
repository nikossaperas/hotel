using System;
using Hotel.iOS.Interfaces;
using static Hotel.iOS.Helpers.NativeDisposer;

namespace Hotel.iOS
{
    public partial class MealRequestBasketItemHeaderUITableViewCell : AbstractTableViewCell, ISpecialDisposable
    {
        private IOnClickListener ClickListener;

        public MealRequestBasketItemHeaderUITableViewCell(IntPtr handle) : base(handle)
        {
        }

        public void SetListener(IOnClickListener clickListener)
        {
            this.ClickListener = clickListener;
        }

        public void UpdateContent(bool viewmode = false, bool haveOnRestaurant = false)
        {
            if (viewmode)
            {
                this.MealRequestBasketUISegmentedControl.SelectedSegment = haveOnRestaurant ? 0 : 1;
                this.MealRequestBasketUISegmentedControl.Enabled = false;
            }
            else
            {
                this.MealRequestBasketUISegmentedControl.Enabled = true;
            }
        }

        public void SegmentedControlValueChanged(object obj1, object obj2)
        {
            this.ClickListener?.OnClick((int)this.MealRequestBasketUISegmentedControl.SelectedSegment);
        }

        public override void BindSubscriptions()
        {
            this.MealRequestBasketUISegmentedControl.ValueChanged += SegmentedControlValueChanged;
            base.BindSubscriptions();
        }

        public override void DisposeSubscriptions()
        {
            this.MealRequestBasketUISegmentedControl.ValueChanged -= SegmentedControlValueChanged;
            this.ClickListener = null;
            base.DisposeSubscriptions();
        }

        public void SpecialDispose()
        {
            MealRequestBasketUISegmentedControl?.Dispose();
            MealRequestBasketUISegmentedControl = null;
        }
    }
}