using Hotel.iOS.Helpers;
using Hotel.iOS.ViewControllers;
using System;
using UIKit;
using Framework.Common;
using Framework.Helpers;

namespace Hotel.iOS
{
    public partial class BaggageRequestViewController : BasicServiceViewController
    {
        public BaggageRequestViewController(IntPtr handle) : base(handle)
        {

        }

        public override string ServiceType { get => Enums.HotelServices.Baggage.ToString(); }
        public override string ServiceRequestCollectionName { get => Utils.GetCollectionName(Enums.HotelServices.Baggage); }
        public override string ServiceTitle { get => "Baggage Delivery"; }
        public override UIButton ServiceSubmitUIButton { get => this.BaggageRequestSubmitButton; }
        public override UIActivityIndicatorView ServiceActivityIndicator { get => this.BaggageRequestActivityIndicator; }

        public override void InitializeServiceControlls()
        {
            this.BaggageRequestDatePicker.MinimumDate = NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().AddDays(-1));
            this.BaggageRequestDatePicker.MaximumDate = NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().AddDays(1));
            this.BaggageRequestDatePicker.SetDate(NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().Date.AddHours(iOSUtils.GetCurrentLocalDateTime().Hour)), false);
        }

        public override void ResetServiceViewController()
        {
            this.BaggageRequestSegmentedControl.SelectedSegment = 0;
            this.BaggageRequestDatePicker.SetDate(NSDateExtensions.ToNSDate(iOSUtils.GetCurrentLocalDateTime().Date.AddHours(iOSUtils.GetCurrentLocalDateTime().Hour)), false);
        }

        public override string GetActionData()
        {
            string deliveryTime = (iOSUtils.UTCDateTimeToLocal((DateTime)this.BaggageRequestDatePicker.Date).ToString("HH:mm"));
            string deliveryAt = this.BaggageRequestSegmentedControl.SelectedSegment == 0 ? "airport" : "port";

            return $"At the {deliveryAt} on {deliveryTime}";
        }
    }
}