using System.Collections.Generic;
using System.Linq;
using Android.Support.V4.App;
using Android.Views;

namespace Hotel.Droid.Adapters
{
	public class MainFragmentPagerAdapter : FragmentStatePagerAdapter
	{
		private List<Fragment> Fragments { get; set; }
		private Dictionary<int, Fragment> RegisteredFragments { get; set; }

		public MainFragmentPagerAdapter(FragmentManager fragmentManager, List<Fragment> fragments) : base(fragmentManager)
		{
			this.Fragments = fragments;
			this.RegisteredFragments = new Dictionary<int, Fragment>();
		}

		public override int Count
		{
			get { return this.Fragments.Count; }
		}

		public override Fragment GetItem(int position)
		{
			return this.Fragments.ElementAt(position);
		}

		public override Java.Lang.Object InstantiateItem(ViewGroup container, int position)
		{
			Fragment fragment = (Fragment)base.InstantiateItem(container, position);
			this.RegisteredFragments.Add(position, fragment);
			return fragment;
		}

		public override void DestroyItem(ViewGroup container, int position, Java.Lang.Object @object)
		{
			this.RegisteredFragments.Remove(position);
			base.DestroyItem(container, position, @object);
		}

		public Fragment GetRegisteredFragment(int position)
		{
			if (this.RegisteredFragments.ContainsKey(position))
			{
				return this.RegisteredFragments[position];
			}
			return null;
		}
	}
}