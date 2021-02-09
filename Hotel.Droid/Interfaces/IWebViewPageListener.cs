namespace Hotel.Droid.Interfaces
{
	public interface IWebViewPageListener
	{
		void PageStarted();

		void PageFinished();

		void Dispose();
	}
}