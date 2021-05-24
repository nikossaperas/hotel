using Hotel.iOS.Helpers;

namespace Hotel.iOS.Interfaces
{
	public interface IAccountViewController : IDisposableViewController
	{
		iOSEnums.Account AccountItem { get; set; }
	}
}
