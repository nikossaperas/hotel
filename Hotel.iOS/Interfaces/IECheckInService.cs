namespace Hotel.iOS.Interfaces
{
    public interface IECheckInService
    {
        bool IsECheckinServiceCompleted();
        void CompleteECheckIn();
        void ResetECheckIn();
    }
}
