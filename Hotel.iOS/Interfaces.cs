using IlianthosHouses.Helpers;

namespace IlianthosHouses
{
	public interface IDisposableViewController
	{
		void DeActivated();
		void Activated();
	}

	public interface IAccountViewController : IDisposableViewController
	{
		Enums.Account AccountItem { get; set; }
	}

	public interface IDisposableTableCell
	{
		void DisposeSubscriptions();
		void BindSubscriptions();
	}

	public interface IAlertProvider
	{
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
}