using Foundation;
using IlianthosHouses.Helpers;
using IlianthosHouses.ViewControllers;
using System;
using UIKit;

namespace IlianthosHouses
{
    public partial class BaggageRequestViewController : ServicesAbstractViewController
    {
        public BaggageRequestViewController(IntPtr handle) : base(handle)
        {

        }

        public override string ServiceRequest { get => $"{Enums.HotelServices.Baggage}Requests"; }
        public override string ServiceTitle { get => "Do not Disturb"; }
        public override UIButton ServiceSubmitUIButton { get => this.BaggageRequestSubmitButton; }
        public override UIActivityIndicatorView ServiceActivityIndicator { get => this.BaggageRequestActivityIndicator; }

        public override void InitializeServiceControlls()
        {
            this.BaggageRequestDatePicker.MinimumDate = NSDateExtensions.ToNSDate(Utils.GetCurrentLocalDateTime().AddDays(-1));
            this.BaggageRequestDatePicker.MaximumDate = NSDateExtensions.ToNSDate(Utils.GetCurrentLocalDateTime().AddDays(1));
            this.BaggageRequestDatePicker.SetDate(NSDateExtensions.ToNSDate(Utils.GetCurrentLocalDateTime().Date.AddHours(Utils.GetCurrentLocalDateTime().Hour)), false);
        }

        public override void ResetServiceViewController()
        {
            this.BaggageRequestSegmentedControl.SelectedSegment = 0;
            this.BaggageRequestDatePicker.SetDate(NSDateExtensions.ToNSDate(Utils.GetCurrentLocalDateTime().Date.AddHours(Utils.GetCurrentLocalDateTime().Hour)), false);
        }

        public override string GetActionData()
        {
            string deliveryTime = (Utils.UTCDateTimeToLocal((DateTime)this.BaggageRequestDatePicker.Date).ToString("HH:mm"));
            string deliveryAt = this.BaggageRequestSegmentedControl.SelectedSegment == 0 ? "airport" : "port";

            return $"At the {deliveryAt} on {deliveryTime}";
        }
    }
}