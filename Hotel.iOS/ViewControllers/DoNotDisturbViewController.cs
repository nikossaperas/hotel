using System;
using Hotel.iOS.Helpers;
using Hotel.iOS.ViewControllers;
using UIKit;
using Framework.Common;
using Framework.Helpers;

namespace Hotel.iOS
{
    public partial class DoNotDisturbViewController : BasicServiceViewController
    {
        public DoNotDisturbViewController(IntPtr handle) : base(handle)
        {
        }

        public override string ServiceType { get => Enums.RoomServices.DoNotDisturb.ToString(); }
        public override string ServiceRequestCollectionName { get => Utils.GetCollectionName(Enums.RoomServices.DoNotDisturb); } 
        public override string ServiceTitle { get => "Do not Disturb"; }
        public override UIButton ServiceSubmitUIButton { get => this.DoNotDisturbUIButton; }        
        public override UIActivityIndicatorView ServiceActivityIndicator { get => this.DoNotDisturbUIActivityIndicator;}

        public override void InitializeServiceControlls()
        {
            this.DoNotDisturbUIDatePicker.MinimumDate = NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().AddDays(-1));
            this.DoNotDisturbUIDatePicker.MaximumDate = NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().AddDays(1));
            this.DoNotDisturbUIDatePicker.SetDate(NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().Date.AddHours(9)), false);
        }

        public override void ResetServiceViewController()
        {
            this.DoNotDisturbUIDatePicker.SetDate(NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().Date.AddHours(9)), false);
        }

        public override string GetActionData()
        {
            return (iOSUtils.UTCDateTimeToLocal((DateTime)this.DoNotDisturbUIDatePicker.Date).ToString("HH:mm"));
        }
    }
}