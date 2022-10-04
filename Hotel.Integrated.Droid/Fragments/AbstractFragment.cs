using AndroidX.Fragment.App;
using FFImageLoading;
using System;
using System.Threading.Tasks;
using Fragment = AndroidX.Fragment.App.Fragment;

namespace Hotel.Integrated.Droid.Fragments
{
	public abstract class AbstractFragment : Fragment
	{
		public override void OnLowMemory()
		{
			Task.Run(async () => { await ImageService.Instance.InvalidateCacheAsync(FFImageLoading.Cache.CacheType.Memory); });
			GC.Collect(GC.MaxGeneration);
			base.OnLowMemory();
		}

		public override void OnDestroy()
		{			
			base.OnDestroy();
		}
	}	
}