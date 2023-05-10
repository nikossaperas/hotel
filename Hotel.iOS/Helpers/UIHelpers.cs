using System;
using System.Globalization;
using System.Threading.Tasks;
using CoreGraphics;
using CoreImage;
//using FFImageLoading;
using Foundation;
using Framework.Common;
using Framework.Helpers;
using Hotel.iOS.Services;
using Microsoft.AppCenter.Crashes;
using Microsoft.Maui.ApplicationModel;
using UIKit;

namespace Hotel.iOS.Helpers
{
    public static class UIHelpers
    {
        public static string GetHouseImageUrl(string imageName)
        {
            var widthInPixels = (int)Math.Floor(UIScreen.MainScreen.NativeBounds.Size.Width);
            var heightInPixels = (int)Math.Floor((float)(2.0 / 3.0) * widthInPixels);

            return Framework.Helpers.Urls.GetHouseImageUrl(imageName, 100, widthInPixels, heightInPixels);
        }

        public static string GetMealImageUrl(string imageName)
        {
            var widthInPixels = (int)Math.Ceiling(UIScreen.MainScreen.NativeBounds.Size.Width);
            var heightInPixels = (int)Math.Ceiling((float)(2.0 / 3.0) * widthInPixels);

            return Framework.Helpers.Urls.GetMealImageUrl(imageName, widthInPixels, heightInPixels);
        }

        public static int GetPointsFromPixels(int pixels)
        {
            return (int)Math.Ceiling(pixels / UIScreen.MainScreen.Scale);
        }

        public static int GetPixelsFromPoints(int points)
        {
            return (int)Math.Ceiling(points * UIScreen.MainScreen.Scale);
        }

        public static string GetThingsToDoItemsImage(string imageName)
        {
            string finalImageName = imageName;

            if (imageName == "AroundMykonos")
                finalImageName = "Chora";

            if (imageName == "HorseLand")
                finalImageName = "HorseRiding";

            return Framework.Helpers.Urls.GetThingsToDoImageUrl(finalImageName);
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

        public static int GetBreakfastImageWidth()
        {
            return 88;
        }

        public static int GetBreakfastImageHeight()
        {
            return 88;
        }

        public static int GetBreakfastCategoryImageHeight()
        {
            return 165;
        }

        public static int GetHotelShopProductImageHeight()
        {
            return 132;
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

        public static NSAttributedString GetHTMLAttributedTextWithSystemFont(string htmlString)
        {
            //https://stackoverflow.com/questions/2454067/display-html-text-in-uitextview/40875434
            NSError error = null;
            var htmlAttributedString = new NSAttributedString(NSData.FromString(htmlString, NSStringEncoding.Unicode), options: new NSAttributedStringDocumentAttributes { DocumentType = NSDocumentType.HTML }, out _, ref error);
            var attributedString = new NSMutableAttributedString(htmlAttributedString);
            var stringAttributes = new UIStringAttributes { Font = UIFont.SystemFontOfSize(17), ForegroundColor = UIColor.FromCGColor(GetPrimaryDarkColor()), ParagraphStyle = new NSMutableParagraphStyle() { Alignment = UITextAlignment.Center } };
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

        public static NSAttributedString GetHTMLHyperLinkDarkAttributedText(string text, string url)
        {
            var attributedString = new NSMutableAttributedString(text);
            var stringAttributes = new UIStringAttributes { Link = new NSUrl(url), Font = UIFont.FromName("Laila SemiBold", 17), ForegroundColor = UIColor.FromCGColor(UIHelpers.GetCGColorFromRGB(27f, 49f, 71f)), ParagraphStyle = new NSMutableParagraphStyle() { Alignment = UITextAlignment.Left } };
            attributedString.AddAttributes(stringAttributes.Dictionary, new NSRange(0, attributedString.Length));

            return attributedString;
        }

        public static bool IsViewControllerVisible(UIViewController viewController)
        {
            //UIViewController currentViewController = (GetCurrentNavigationController() as UINavigationController).VisibleViewController; //pop over view controller case
            //Handle PageViewContrller case like AccountViewController
            //&& ReferenceEquals(currentViewController, viewController)

            return viewController.IsViewLoaded && (viewController.View.Window != null);
        }

        public static UIViewController FindPresentedViewController()
        {
            UIViewController controller = UIApplication.SharedApplication?.KeyWindow?.RootViewController;

            if (controller == null)
                return null;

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

        public static float GetTabBarHeight()
        {
            float tabBarHeight;
            var tabBar = (UIHelpers.GetCurrentNavigationController() as UINavigationController)?.TabBarController?.TabBar;

            if (tabBar != null)
                tabBarHeight = (float)tabBar.Frame.Size.Height;
            else
                tabBarHeight = 49;

            return tabBarHeight;
        }

        public static float GetSnackBarBottomMargin()
        {
            float tabBarHeight = GetTabBarHeight();
            var safeArea = UIApplication.SharedApplication.KeyWindow.SafeAreaInsets.Bottom;
            return (float)(tabBarHeight - safeArea + 11);
        }

        public static CGColor GetCGColorFromRGB(float red, float green, float blue)
        {
            return new CGColor(red / 255f, green / 255f, blue / 255f);
        }

        public static CGColor GetCyrcleBackgroundColor()
        {
            return GetCGColorFromRGB(139, 153, 168);//8B99A8
        }

        public static CGColor GetPrimaryDarkColor()
        {
            return GetCGColorFromRGB(27, 49, 71);
        }

        public static CGColor GetPrimaryLightColor()
        {
            return GetCGColorFromRGB(190, 204, 219);
        }

        public static CGColor GetPrimaryBackgroundColor()
        {
            return GetCGColorFromRGB(255, 255, 245);
        }

        public static CGColor GetPrimaryRedColor()
        {
            return GetCGColorFromRGB(153, 0, 0);
        }

        public static CGColor GetGreenColor()
        {
            return GetCGColorFromRGB(0, 128, 0);
        }

        public static CGColor GetWhiteColor()
        {
            return GetCGColorFromRGB(255, 255, 255);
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

        public static int GetFadeOutAnimationDuration()
        {
            return 3;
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

        public static int GetStandardImageHalfHeightPixels()
        {
            int standardImageHeightInPixels = GetPixelsFromPoints((int)GetStandardImageHeight());
            return (int)Math.Ceiling(standardImageHeightInPixels / 2.0);
        }

        public static void PreloadRequiredImages()
        {
            try
            {
                Task.Run(async () =>
                {
                    int? height = null;
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        height = GetStandardImageHalfHeightPixels();
                    });

                    if (!ServicesProvider.ImageKeysHolder.IsImageInCache($"ImageLoading_{default(int)}_{(int)height}", Enums.ImageType.Common.ToString()))
                        PreloadRequiredImage("ImageLoading", default(int), (int)height);
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public static void PreloadRequiredImage(string imageName, int width, int height)
        {
            try
            {
                // FFImageLoading.Work.TaskParameter getLoadingImageTask = ImageService.Instance
                //.LoadUrl(Urls.GetGifImageUrl(imageName, width, height))
                //.CacheKey($"{imageName}_{width}_{height}")
                //.DownSample(width, height)
                //.Retry(Constants.ImageRetryAttempts)
                //.Success(() =>
                //{
                //    ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Common.ToString(), $"{imageName}_{width}_{height}");
                //});
                //    await getLoadingImageTask.PreloadAsync();

                ImageCaching.Nuke.ImagePipeline.Shared.LoadImageWithUrl(NSUrl.FromString(Urls.GetGifImageUrl(imageName, width, height)), (image, somestring) =>
                {
                    if (image != null)
                        Task.Run(() => { ServicesProvider.ImageKeysHolder.AddImageInCache(Enums.ImageType.Common.ToString(), $"{imageName}_{width}_{height}"); });
                });
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        #region Extensions  
        public static void AddBorder(this UIView view, CGColor color, BorderSide side, float width)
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


        public static UIImage Grayscale(this UIImage image)
        {
            try
            {
                nfloat fWidth = image.Size.Width;
                nfloat fHeight = image.Size.Height;
                CGRect imageRect = new CGRect(0, 0, image.Size.Width, image.Size.Height);
                using (var colorSpace = CGColorSpace.CreateDeviceGray())
                using (var context = new CGBitmapContext(IntPtr.Zero, (int)imageRect.Width, (int)imageRect.Height, 8, 0, colorSpace, CGImageAlphaInfo.None))
                {
                    if (image.Orientation == UIImageOrientation.Up)
                    {   // correct orientation
                        context.DrawImage(imageRect, image.CGImage);
                    }
                    else
                    {   // need to rotate image so that rectangle overlays match
                        UIGraphics.BeginImageContextWithOptions(image.Size, false, 0);
                        image.Draw(new CGRect(0, 0, (double)fWidth, (double)fHeight));
                        var img = UIGraphics.GetImageFromCurrentImageContext();
                        UIGraphics.EndImageContext();
                        context.DrawImage(new CGRect(0, 0, (double)fWidth, (double)fHeight), img.CGImage);
                    }

                    using (var imageRef = context.ToImage())
                        return new UIImage(imageRef);
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                return null;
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
