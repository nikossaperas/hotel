namespace Hotel.iOS.Interfaces
{
	public interface IAlertProvider
	{
		void ShowAndAutoDismiss(string message, IOnClickListener buttonClickListener = null);
		void Show(string message, IOnClickListener buttonClickListener = null);
		void Dismiss();
	}
}
