using System.Collections.Generic;
using System.Linq;
using Android.Views;
using AndroidX.Fragment.App;
using Hotel.Integrated.Droid.Fragments;
using Fragment = AndroidX.Fragment.App.Fragment;
using FragmentManager = AndroidX.Fragment.App.FragmentManager;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Adapters
{
	//Since AndroidX FragmentStatePager Adapter is depricated - use ViewPager2 with Fragment instead https://stackoverflow.com/questions/51131172/fragmentstatepageradapter-is-deprecated-from-api-27 
	public class CustomPagerAdapter : FragmentStatePagerAdapter 
	{
		private List<Fragment> fragments;
		private Dictionary<int, Fragment> registeredFragments;
		public CustomPagerAdapter(FragmentManager fragmentManager, List<Fragment> fragments) : base(fragmentManager, BehaviorResumeOnlyCurrentFragment)
		{
			this.fragments = fragments;
			this.registeredFragments = new Dictionary<int, Fragment>();
		}

		public override int Count => this.fragments == null ? 0 : this.fragments.Count;

		public override Fragment GetItem(int position)
		{
			return this.fragments.ElementAt(position);
		}

		public override Java.Lang.Object InstantiateItem(ViewGroup container, int position)
		{
			Fragment fragment = (Fragment)base.InstantiateItem(container, position);
			this.registeredFragments.Add(position, fragment);
			return fragment;
		}

		public override void DestroyItem(ViewGroup container, int position, Java.Lang.Object @object)
		{
			this.registeredFragments.Remove(position);
			base.DestroyItem(container, position, @object);
		}

		public Fragment GetRegisteredFragment(int position)
		{
			if (this.registeredFragments.ContainsKey(position))
			{
				return this.registeredFragments[position];
			}
			return null;
		}

		public void DisposeSubscriptions()
		{
			this.fragments.ForEach(f=>(f as ThingsToDoItemFragment)?.DisposeSubscriptions());
			
			this.fragments.Clear();
			this.registeredFragments.Clear();			
		}
	}
}