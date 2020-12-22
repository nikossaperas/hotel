using System;
using System.Globalization;
using CoreGraphics;
using Foundation;
using UIKit;
using Framework.Interfaces;

namespace Hotel.iOS.Helpers
{
    public static class UIHelpers
    {
        public const string ListenConnectionString = "Endpoint=sb://hotelhubsnamespace.servicebus.windows.net/;SharedAccessKeyName=DefaultListenSharedAccessSignature;SharedAccessKey=YXadi5dq9f8I2eBqOjDGEatcNITly0QBVpqjZG0Ykiw=";
        public const string NotificationHubName = "Hotel";

        public static string GetUpdateBasicServiceStatusUrl(string service,string requestkey,int newStatus)
        {
            string partnerInstallationId = "NaN";
            return $"https://ilianthoshouses.com/UpdateStatus/BasicService/{service}/{requestkey}/{newStatus}/{partnerInstallationId}";
        }

        public static string GetUpdateMealRequestStatusUrl(string requestkey, int newStatus)
        {
            string partnerInstallationId = "NaN";
            return $"https://ilianthoshouses.com/UpdateStatus/MealRequest/{requestkey}/{newStatus}/{partnerInstallationId}";
        }

        public static string GetUpdateTransferRequestStatusUrl(string requestkey, int newStatus)
        {
            string partnerInstallationId = "NaN";
            return $"https://ilianthoshouses.com/UpdateStatus/{requestkey}/{newStatus}/{partnerInstallationId}";
        }

        public static string GetFirebaseCollectionName<T>() where T : IRequestModel
        {
            return typeof(T).Name.Replace("Model", "").Trim() + "s";
        }

        public static string GetServiceRequestUrl<T>() where T: IRequestModel
        {
            return "https://ilianthos-houses.firebaseio.com/" + GetFirebaseCollectionName<T>();
        }

        public static string GetTransferRequestUrl()
        {
            return "https://ilianthos-houses.firebaseio.com/TransferRequests";
        }

        public static string GetMealRequestUrl()
        {
            return "https://ilianthos-houses.firebaseio.com/MealRequests";
        }

        public static string GetServiceRequestUrl(string serviceRequest)
        {
            return $"https://ilianthos-houses.firebaseio.com/{serviceRequest}";
        }

        public static string GetMealMenuVersionUrl()
        {
            return "https://ilianthos-houses.firebaseio.com/MealMenu/Version";
        }

        public static string GetMealMenuUrl()
        {
            return "https://ilianthoshouses.com/GetMealMenu";
        }

        public static string GetSendTransferRequestNotificationToPartnerUrl(string key)
        {
            return "https://www.ilianthoushouses.com/SendTransferRequestNotificationToPartner/{key}";
        }

        public static string GetEventsUrl()
        {
            return "https://www.ilianthoshouses.com/Notifications/en/all?type=json";
        }

        public static string GetSendMealRequestNotificationToPartnerUrl(string key)
        {
            return $"https://www.ilianthoushouses.com/SendMealRequestNotificationToPartner/{key}";
        }

        public static string GetInformationItemsUrl(string infoOption)
        {
            return $"https://www.ilianthoshouses.com/InfoItems/{infoOption}?type=json";
        }

        public static string GetVerifyReservationUrl(string reservationCode, string installationId)
        {
            return $"https://www.ilianthoshouses.com/VerifyReservation/{reservationCode}/{installationId}";
        }

        public static string GetVerifyReservationSendMailUrl()
        {
            return $"https://www.ilianthoshouses.com/VerifyReservationMail";
        }

        public static string GetSubmitPaymentUrl(string requestKey, string requestType, string installationId, string paymentId)
        {
            return $"https://www.ilianthoshouses.com/Checkouts/SubmitPayment/{requestKey}/{requestType}/{installationId}/{paymentId}";
        }

        public static string GetHouseModelsUrl()
        {
            return "https://www.ilianthoshouses.com/literals/en?type=json";
        }

        public static string GetHouseImageUrl(string imageName)
        {
            var widthInPixels = (int)Math.Floor(UIScreen.MainScreen.NativeBounds.Size.Width);
            var heightInPixels = (int)Math.Floor((float)(2.0 / 3.0) * widthInPixels);

            return $"https://www.ilianthoshouses.com/HouseImages/{imageName}/{100}/{widthInPixels}/{heightInPixels}";
        }

        public static string GetMealImageUrl(string imageName)
        {
            var widthInPixels = (int)Math.Ceiling(UIScreen.MainScreen.NativeBounds.Size.Width);
            var heightInPixels = (int)Math.Ceiling((float)(2.0 / 3.0) * widthInPixels);

            return $"https://ilianthoshouses.com/MealImages/{imageName}/100/{widthInPixels}/{heightInPixels}";
        }

        public static string GetThingsToDoItemsImage(string imageName)
        {
            string finalImageName = imageName;

            if (imageName == "AroundMykonos")
                finalImageName = "Chora";

            if (imageName == "HorseLand")
                finalImageName = "HorseRiding";

            return $"https://www.ilianthoshouses.com/ThingsToDoItemsImages/{finalImageName}";
        }

        public static string GetNotificationImageUrl(string imageName)
        {
            return $"https://www.ilianthoshouses.com/NotificationImages/{imageName}";
        }

        public static string GetInformationImageUrl(string imageName)
        {
            return $"https://www.ilianthoshouses.com/InfoItemsImages/{imageName}";
        }

        public static float GetStandardImageWidth()
        {
            var appDelegate = UIApplication.SharedApplication.Delegate as AppDelegate;
            return (float)appDelegate.Window.RootViewController.View.Bounds.Width;
        }

        public static float GetStandardImageHeight()
        {
            var width = GetStandardImageWidth();
            return (float)(2.0 / 3.0) * width;
        }

        public static float GetScreenWidth()
        {
            var appDelegate = UIApplication.SharedApplication.Delegate as AppDelegate;
            return (float)appDelegate.Window.RootViewController.View.Bounds.Width;
        }

        public static float GetScreenHeight()
        {
            var appDelegate = UIApplication.SharedApplication.Delegate as AppDelegate;
            return (float)appDelegate.Window.RootViewController.View.Bounds.Height;
        }

        public static float GetTransferRequestCellHeight()
        {
            return 175;
        }

        public static int GetTableCellsMargin()
        {
            return 5;
        }

        public static int GetCornerRadius()
        {
            return 4;
        }

        public static int GetBorderWidth()
        {
            return 1;
        }

        public static string GetHouseTitle(iOSEnums.Houses house)
        {
            switch (house)
            {
                case iOSEnums.Houses.Helios:
                    return iOSEnums.Houses.Helios.ToString() + " Villa";
                case iOSEnums.Houses.Anthos:
                    return iOSEnums.Houses.Anthos.ToString() + " House";
                case iOSEnums.Houses.Faethon:
                    return iOSEnums.Houses.Faethon.ToString() + "House";
                default:
                    return string.Empty;
            }
        }

        public static string GetDecimalStringFormatted(string decimalString)
        {
            return decimal.Parse(decimalString, new NumberFormatInfo() { NumberDecimalSeparator = ".", NumberDecimalDigits = 2 }).ToString("N", CultureInfo.InvariantCulture);
        }

        public static NSAttributedString GetHTMLAttributedText(string htmlString)
        {
            NSError error = null;
            var htmlAttributedString = new NSAttributedString(htmlString, new NSAttributedStringDocumentAttributes { DocumentType = NSDocumentType.HTML, StringEncoding = NSStringEncoding.UTF8 }, ref error);
            var attributedString = new NSMutableAttributedString(htmlAttributedString);
            var stringAttributes = new UIStringAttributes { Font = UIFont.FromName("Laila Medium", 17), ForegroundColor = UIColor.White, ParagraphStyle = new NSMutableParagraphStyle() { Alignment = UITextAlignment.Center } };
            attributedString.AddAttributes(stringAttributes.Dictionary, new NSRange(0, attributedString.Length));
            return attributedString;
        }

        public static NSAttributedString GetHTMLHyperLinkAttributedText(string text, string url)
        {
            var attributedString = new NSMutableAttributedString(text);
            var stringAttributes = new UIStringAttributes { Link = new NSUrl(url), Font = UIFont.FromName("Laila SemiBold", 17), ForegroundColor = UIColor.White, ParagraphStyle = new NSMutableParagraphStyle() { Alignment = UITextAlignment.Left } };
            attributedString.AddAttributes(stringAttributes.Dictionary, new NSRange(0, attributedString.Length));

            return attributedString;
        }

        public static bool IsViewConstrollerVisible(UIViewController viewController)
        {            
           return viewController.IsViewLoaded && (viewController.View.Window != null);
        }

        public static UIViewController FindPresentedViewController()
        {
            UIViewController controller = UIApplication.SharedApplication.KeyWindow.RootViewController;
            while (controller.PresentedViewController != null)
            {
                controller = controller.PresentedViewController;
            }

            return controller;
        }

        public static UIViewController GetCurrentViewController()
        {
            return FindTopViewController(FindPresentedViewController());
        }

        public static UIViewController FindTopViewController(UIViewController controller)
        {
            switch (controller)
            {
                case UINavigationController navigationController:
                    controller = navigationController.TopViewController;
                    return FindTopViewController(controller);
                case UITabBarController barController:
                    controller = barController.SelectedViewController;
                    return FindTopViewController(controller);
                default:
                    return controller;
            }
        }

        public static UIViewController GetCurrentNavigationController()
        {
            var topViewController = FindTopViewController(FindPresentedViewController());
            return topViewController.ParentViewController as UINavigationController;
        }

        public static float GetSnackBarBottomMargin()
        {
            var tabBarHeight = (float)(UIHelpers.GetCurrentNavigationController() as UINavigationController).TabBarController.TabBar.Frame.Size.Height;
            var safeArea = UIApplication.SharedApplication.KeyWindow.SafeAreaInsets.Bottom;
            return (float)(tabBarHeight - safeArea + 11);
        }

        public static CGColor GetCGColorFromRGB(float red,float green,float blue)
        {
            return new CGColor(red/255f, green/255f, blue/255f);
        }

        public static int GetBasketHeaderCellHeight()
        {            
            return 122;
        }

        public static int GetBasketFooterCellHeight()
        {
            return 45;
        }

        public static int GetBasketNotesLabelHeight()
        {
            return 33;
        }

        public static int GetBasketItemCellHeight()
        {
            return 88;
        }

        public static int GetStandardPadding()
        {
            return 11;
        }  

        public static nfloat GetHeightForLabel()
        {
            //NSString nsString = new NSString("Nikos");
            //UIStringAttributes attribs = new UIStringAttributes { Font = UIFont.SystemFontOfSize(17) };

            //var width = GetScreenWidth() - (2 * GetStandardPadding());
            //var constraintRect = new CGSize(width: width, height: nfloat.MaxValue);
            //CGRect rect = nsString.GetBoundingRect(constraintRect, NSStringDrawingOptions.UsesLineFragmentOrigin | NSStringDrawingOptions.UsesFontLeading, attribs, null);
            //var height = rect.Height;

            return 22 + GetStandardPadding();
        }

        //public static NSAttributedString GetNSAttributedString(string text)
        //{
        //    var totalHeight = GetHeightForLabel(text);
        //    var totalLines = text.ToCharArray().ToList().Count(x=>x.ToString()==Environment.NewLine)+1;

        //    var nsAttributedString = new NSMutableAttributedString(text.Trim());
        //    var nsMutableParagrapshStyle = new NSMutableParagraphStyle();
        //    nsMutableParagrapshStyle.LineSpacing = 0;            
        //    nsMutableParagrapshStyle.LineBreakMode = UILineBreakMode.WordWrap;
        //    nsMutableParagrapshStyle.MinimumLineHeight = totalHeight/totalLines;
        //    nsMutableParagrapshStyle.MaximumLineHeight = totalHeight/totalLines;
        //    nsMutableParagrapshStyle.Alignment = UITextAlignment.Left;
        //    nsMutableParagrapshStyle.ParagraphSpacingBefore = 0;
        //    nsMutableParagrapshStyle.ParagraphSpacing = 0;

        //    nsAttributedString.AddAttribute(UIStringAttributeKey.ParagraphStyle, nsMutableParagrapshStyle,new NSRange(0,text.ToCharArray().Length));
        //    nsAttributedString.AddAttribute(UIStringAttributeKey.Font, UIFont.FromName("Laila Medium", 17), new NSRange(0, text.ToCharArray().Length));
        //    return nsAttributedString;
        //}

        #region Extensions  
        public static void AddBorder(this UIView view, CoreGraphics.CGColor color, BorderSide side, float width)
        {
            var border = new UIView();
            border.TranslatesAutoresizingMaskIntoConstraints = false;
            border.BackgroundColor = new UIColor(color);
            view.AddSubview(border);

            var topConstraint = view.TopAnchor.ConstraintEqualTo(border.TopAnchor);
            var rightConstraint = view.TrailingAnchor.ConstraintEqualTo(border.TrailingAnchor);
            var bottomConstraint = view.BottomAnchor.ConstraintEqualTo(border.BottomAnchor);

            var leftConstraint = view.LeadingAnchor.ConstraintEqualTo(border.LeadingAnchor);
            var heightConstraint = border.HeightAnchor.ConstraintEqualTo(width);
            var widthConstraint = border.WidthAnchor.ConstraintEqualTo(width);

            switch (side)
            {
                case BorderSide.top:
                    NSLayoutConstraint.ActivateConstraints(new[] { leftConstraint, topConstraint, rightConstraint, heightConstraint });
                    break;
                case BorderSide.right:
                    NSLayoutConstraint.ActivateConstraints(new[] { topConstraint, rightConstraint, bottomConstraint, widthConstraint });
                    break;
                case BorderSide.bottom:
                    NSLayoutConstraint.ActivateConstraints(new[] { rightConstraint, bottomConstraint, leftConstraint, heightConstraint });
                    break;
                case BorderSide.left:
                    NSLayoutConstraint.ActivateConstraints(new[] { bottomConstraint, leftConstraint, topConstraint, widthConstraint });
                    break;
            }
        }

        public enum BorderSide
        {
            top,
            bottom,
            left,
            right
        }

        #endregion
    }
}
