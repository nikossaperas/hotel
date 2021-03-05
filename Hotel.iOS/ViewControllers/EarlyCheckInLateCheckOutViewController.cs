using Hotel.iOS.Helpers;
using Hotel.iOS.ViewControllers;
using System;
using UIKit;
using Framework.Common;
using Framework.Helpers;

namespace Hotel.iOS
{
    public partial class EarlyCheckInLateCheckOutViewController : BasicServiceViewController
    {
        public Enums.HotelServices SelectedService { get; set; }

        public override string ServiceType { get => this.SelectedService.ToString(); }
        public override string ServiceRequestCollectionName { get => Utils.GetCollectionName(this.SelectedService); }
        public override string ServiceTitle { get => this.SelectedService == Enums.HotelServices.EarlyCheckIn ? "Early CheckIn" : "Late CheckOut"; }
        public override string ServiceTitleUILabelText { get => this.SelectedService == Enums.HotelServices.EarlyCheckIn ? "I would like to check in early,at:" : "I would like to check out late,at:"; }

        public override UILabel ServiceTitleUILabel { get => this.EarlyChckInLateCheckOutUILabel; }
        public override UIButton ServiceSubmitUIButton { get => this.EarlyCheckInLateCheckOutUIButton; }        
        public override UIActivityIndicatorView ServiceActivityIndicator { get => this.EarlyCheckInLateCheckOutUIActivityIndicator; }

        public override void InitializeServiceControlls()
        {
            this.EarlyCheckInLateCheckOutUIDatePicker.MinimumDate = NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().AddDays(-1));
            this.EarlyCheckInLateCheckOutUIDatePicker.MaximumDate = NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().AddDays(1));
            this.EarlyCheckInLateCheckOutUIDatePicker.SetDate(NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().Date.AddHours(9)), false);
        }

        public override string GetActionData()
        {
            return (iOSUtils.UTCDateTimeToLocal((DateTime)this.EarlyCheckInLateCheckOutUIDatePicker.Date).ToString("HH:mm"));
        }

        public override void ResetServiceViewController()
        {
            this.EarlyCheckInLateCheckOutUIDatePicker.SetDate(NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().Date.AddHours(9)), false);
        }

        public EarlyCheckInLateCheckOutViewController(IntPtr handle) : base(handle)
        {


        }     
    }
}