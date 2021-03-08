using System.Threading.Tasks;
using Firebase.Auth;
using Firebase.Database;
using Hotel.iOS.Helpers;

namespace Hotel.iOS.Interfaces
{
	public interface IDisposableViewController
	{
		void DeActivated();
		void Activated();
	}

	public interface IAccountViewController : IDisposableViewController
	{
		iOSEnums.Account AccountItem { get; set; }
	}

	public interface IDisposableTableCell
	{
		void DisposeSubscriptions();
		void BindSubscriptions();
	}

	public interface IAlertProvider
	{
		void ShowAndAutoDismiss(string message, IOnClickListener buttonClickListener = null);
		void Show(string message, IOnClickListener buttonClickListener = null);
		void Dismiss();
	}

	public interface IOnClickListener
	{
		void OnClick(object input = null);		
	}	

	public interface IOnDismissedListener
    {
		void OnDismissed();
    }

	public interface IFirebaseClient
	{
		User User { get; set; }

		Database Instance { get; set; }

		Auth AuthInstance { get; set; }

		Task Authorize();

		void Unauthorize();

		Task<string> GetIdToken();
	}

	public interface IStaticDataHolder
	{
		void AddStaticObject(string key, object actualobject);
		void RemoveStaticObject(string key);
		object GetStaticObject(string key);
	}
}