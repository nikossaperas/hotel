using System.Threading.Tasks;

namespace Hotel.iOS.Interfaces
{
    public interface IECheckInService
    {
        Task<bool> IsECheckinServiceCompleted();
        Task CompleteECheckIn();
        void ResetECheckIn();        
        bool IsECheckinServiceUploadCompleted();        
        void CompleteECheckInUplaod();
        void ResetECheckInUplaod();
        Task<bool> CheckECheckInSubmition();
    }
}
