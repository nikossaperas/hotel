namespace Hotel.Integrated.Droid.Interfaces
{
	public interface IWebViewPageListener
	{
		void PageStarted();

		void PageFinished();

		void Dispose();
	}
}