using System;
using Android.Content;
using Android.Views;
using AndroidX.RecyclerView.Widget;

namespace Hotel.Integrated.Droid.Helpers
{
    public sealed class CenterZoomLayoutManager : LinearLayoutManager
    {
        private float mShrinkAmount = 0.15f;

        private float mShrinkDistance = 0.9f;

        public CenterZoomLayoutManager(Context context) : base(context)
        {

        }

        public CenterZoomLayoutManager(Context context, int orientation, bool reverseLayout) : base(context, orientation, reverseLayout)
        {

        }

        public override void SmoothScrollToPosition(RecyclerView recyclerView, RecyclerView.State state, int position)
        {
            LinearSmoothScroller smoothScroller = new LinearSmoothScroller(recyclerView.Context);
            smoothScroller.TargetPosition = position;
            StartSmoothScroll(smoothScroller);
        }

        public override void OnLayoutChildren(RecyclerView.Recycler recycler, RecyclerView.State state)
        {
            base.OnLayoutChildren(recycler, state);
            ScrollVerticallyBy(0, recycler, state);
        }

        public override int ScrollHorizontallyBy(int dx, RecyclerView.Recycler recycler, RecyclerView.State state)
        {
            int orientation = Orientation;
            if ((orientation == Horizontal))
            {
                int scrolled = base.ScrollHorizontallyBy(dx, recycler, state);
                float midpoint = (Width / 2f);
                float d0 = 0f;
                float d1 = (this.mShrinkDistance * midpoint);
                float s0 = 1f;
                float s1 = (1f - this.mShrinkAmount);
                for (int i = 0; (i < ChildCount); i++)
                {
                    View child = GetChildAt(i);
                    float childMidpoint = ((GetDecoratedRight(child) + GetDecoratedLeft(child))
                                / 2f);
                    float d = Math.Min(d1, Math.Abs((midpoint - childMidpoint)));
                    float scale = (s0
                                + ((s1 - s0)
                                * ((d - d0)
                                / (d1 - d0))));
                    child.ScaleX = scale;
                    child.ScaleY = scale;
                }
                return scrolled;
            }
            else
            {
                return 0;
            }
        }
    }
}