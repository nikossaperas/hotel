namespace Hotel.iOS.Interfaces
{
	public interface IDisposableTableCell
	{
		void DisposeCell();
		void DisposeSubscriptions();
		void BindSubscriptions();
	}
}
