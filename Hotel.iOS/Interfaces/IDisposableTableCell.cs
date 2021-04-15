namespace Hotel.iOS.Interfaces
{
	public interface IDisposableTableCell
	{
		void DisposeSubscriptions();
		void BindSubscriptions();
	}
}
