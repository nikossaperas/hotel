using AndroidX.Fragment.App;
using FFImageLoading;
using System.Threading.Tasks;

namespace Hotel.Droid.Fragments
{
	public abstract class AbstractFragment : Fragment
	{
		public override void OnLowMemory()
		{
			Task.Run(async () => { await ImageService.Instance.InvalidateCacheAsync(FFImageLoading.Cache.CacheType.Memory); });
			base.OnLowMemory();
		}
	}
}