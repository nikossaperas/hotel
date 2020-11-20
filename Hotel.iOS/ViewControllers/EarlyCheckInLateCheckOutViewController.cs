using Foundation;
using IlianthosHouses.Helpers;
using IlianthosHouses.ViewControllers;
using System;
using UIKit;

namespace IlianthosHouses
{
    public partial class EarlyCheckInLateCheckOutViewController : ServicesAbstractViewController
    {
        public Enums.HotelServices SelectedService { get; set; }

        public override string ServiceRequest { get => $"{this.SelectedService}Requests"; }
        public override string ServiceTitle { get => this.SelectedService == Enums.HotelServices.EarlyCheckIn ? "Early CheckIn" : "Late CheckOut"; }
        public override string ServiceTitleUILabelText { get => this.SelectedService == Enums.HotelServices.EarlyCheckIn ? "I would like to check in early,at:" : "I would like to check out late,at:"; }

        public override UILabel ServiceTitleUILabel { get => this.EarlyChckInLateCheckOutUILabel; }
        public override UIButton ServiceSubmitUIButton { get => this.EarlyCheckInLateCheckOutUIButton; }        
        public override UIActivityIndicatorView ServiceActivityIndicator { get => this.EarlyCheckInLateCheckOutUIActivityIndicator; }

        public override void InitializeServiceControlls()
        {
            this.EarlyCheckInLateCheckOutUIDatePicker.MinimumDate = NSDateExtensions.ToNSDate(Utils.GetCurrentLocalDateTime().AddDays(-1));
            this.EarlyCheckInLateCheckOutUIDatePicker.MaximumDate = NSDateExtensions.ToNSDate(Utils.GetCurrentLocalDateTime().AddDays(1));
            this.EarlyCheckInLateCheckOutUIDatePicker.SetDate(NSDateExtensions.ToNSDate(Utils.GetCurrentLocalDateTime().Date.AddHours(9)), false);
        }

        public override string GetActionData()
        {
            return (Utils.UTCDateTimeToLocal((DateTime)this.EarlyCheckInLateCheckOutUIDatePicker.Date).ToString("HH:mm"));
        }

        public override void ResetServiceViewController()
        {
            this.EarlyCheckInLateCheckOutUIDatePicker.SetDate(NSDateExtensions.ToNSDate(Utils.GetCurrentLocalDateTime().Date.AddHours(9)), false);
        }

        public EarlyCheckInLateCheckOutViewController(IntPtr handle) : base(handle)
        {


        }     
    }
}