namespace Hotel.iOS.Interfaces
{
    public interface IECheckInService
    {
        bool IsECheckinServiceCompleted();
        void CompleteECheckIn();
        void ResetECheckIn();        
        bool IsECheckinServiceUploadCompleted();        
        void CompleteECheckInUplaod();
        void ResetECheckInUplaod();
        void CheckECheckInSubmition();
    }
}
