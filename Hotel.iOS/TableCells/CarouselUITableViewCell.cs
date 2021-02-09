using Foundation;
using System;
using System.Collections.Generic;
using System.Linq;
using CoreGraphics;
using UIKit;
using Hotel.iOS.Helpers;
using Hotel.iOS.Models;
using ObjCRuntime;
using FFImageLoading;
using System.Reactive.Linq;
using System.Threading;
using System.Reactive.Concurrency;
using Framework.Models;

namespace Hotel.iOS
{
    public partial class CarouselUITableViewCell : AbstractTableViewCell
    {
        private IDisposable _NextImageClickObservable;
        private IDisposable _PreviousImagelickObservable;

        public CarouselUITableViewCell (IntPtr handle) : base (handle)
        {
        }

        public void BindData(House houseModel)
        {
            //Carousel
            this.CarouselUICollectionView.RegisterClassForCell(typeof(CarouselViewCell), new NSString("CarouselCellId"));
            this.CarouselUICollectionView.DataSource = new CarouselCollectionViewDataSource(houseModel.Images?.Select(i=>new string(i)).ToList()??new List<string>());
            this.CarouselUICollectionView.CollectionViewLayout = new CarouselCollectionViewLayout();
            this.CarouselUICollectionView.CollectionViewLayout.RegisterClassForDecorationView(typeof(CarouselDecorationView), new NSString("CarouselDecorationView"));
            this.CarouselUICollectionView.Delegate = new CarouselCollectionViewDelegate();
            this.CarouselUICollectionView.PagingEnabled = true;
            this.CarouselUICollectionView.ClipsToBounds = true;
        }

        public override void BindSubscriptions()
        {
            base.BindSubscriptions();
            this._NextImageClickObservable = this._NextImageClickObservable ?? Observable.FromEventPattern(
                  handler => this.CarouselNextButton.TouchUpInside += handler,
                  handler => this.CarouselNextButton.TouchUpInside -= handler)
              .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Framework.Common.Constants.ThrottleMillisecondsSecondsDuration / 2)))
              .SelectMany(x => x.Take(1))
              .SubscribeOn(TaskPoolScheduler.Default)
              .ObserveOn(SynchronizationContext.Current)
              .Subscribe(onNext: (obj) =>
              {
                  var currentPage = this.CarouselUICollectionView.IndexPathsForVisibleItems.FirstOrDefault() ?? NSIndexPath.FromItemSection(0, 0);

                  // Check you are in range of UICollectionView's count)
                  if (currentPage.Item + 1 < this.CarouselUICollectionView.DataSource.GetItemsCount(this.CarouselUICollectionView, 0))
                  {
                      var scrollIndex = NSIndexPath.FromItemSection(currentPage.Item + 1, 0);
                      this.CarouselUICollectionView.ScrollToItem(scrollIndex, UICollectionViewScrollPosition.CenteredHorizontally, true);
                  }
              });

            this._PreviousImagelickObservable = this._PreviousImagelickObservable ?? Observable.FromEventPattern(
                  handler => this.CarouselBackButton.TouchUpInside += handler,
                  handler => this.CarouselBackButton.TouchUpInside -= handler)
              .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Framework.Common.Constants.ThrottleMillisecondsSecondsDuration / 2)))
              .SelectMany(x => x.Take(1))
              .SubscribeOn(TaskPoolScheduler.Default)
              .ObserveOn(SynchronizationContext.Current)
              .Subscribe(onNext: (obj) =>
              {
                  var currentPage = this.CarouselUICollectionView.IndexPathsForVisibleItems.FirstOrDefault() ?? NSIndexPath.FromItemSection(0, 0);

                  // Check you are in range of UICollectionView's count)
                  if (currentPage.Item - 1 >= 0)
                  {
                      var scrollIndex = NSIndexPath.FromItemSection(currentPage.Item - 1, 0);
                      this.CarouselUICollectionView.ScrollToItem(scrollIndex, UICollectionViewScrollPosition.CenteredHorizontally, true);
                  }
              });
        }

        public override void DisposeSubscriptions()
        {
            base.DisposeSubscriptions();
            this._NextImageClickObservable?.Dispose();
            this._NextImageClickObservable = null;
            this._PreviousImagelickObservable?.Dispose();
            this._PreviousImagelickObservable = null;            
        }

        private class CarouselViewCell : UICollectionViewCell
        {
            [Export("initWithFrame:")]
            public CarouselViewCell(CGRect frame) : base(frame)
            {
                ContentView.Layer.BorderColor = UIColor.Clear.CGColor;
                ContentView.Layer.BorderWidth = 0.0f;
                ContentView.BackgroundColor = UIColor.Clear;
                this.ImageView = new UIImageView(new CGRect(0, 0, UIHelpers.GetStandardImageWidth(), UIHelpers.GetStandardImageHeight()));
                this.ImageView.Center = ContentView.Center;
                ContentView.AddSubview(ImageView);
            }

            private string _imageName;
            public string ImageName
            {
                set
                {
                    if (value != _imageName)
                    {
                        _imageName = value;
                        UpdateContent();
                    }
                }
                get => _imageName;
            }

            UIImageView ImageView;

            [Export("custom")]
            void Custom()
            {
                // Put all your custom menu behavior code here
            }

            private void UpdateContent()
            {
                this.ImageView.Image = null;

                ImageService.Instance.LoadUrl(UIHelpers.GetHouseImageUrl(this.ImageName))
                    .LoadingPlaceholder("Loading", FFImageLoading.Work.ImageSource.ApplicationBundle).Retry(Framework.Common.Constants.ImageRetryAttempts)
                    .FadeAnimation(true)
                    .Into(this.ImageView);
            }

            public override bool CanPerform(Selector action, NSObject withSender)
            {
                return true;
            }
        }

        public class CarouselCollectionViewDataSource : UICollectionViewDataSource
        {
            static NSString CarouselCellId = new NSString("CarouselCellId");
            private List<string> Images { get; set; }

            public CarouselCollectionViewDataSource(List<string> images)
            {
                this.Images = images;
            }

            public override nint NumberOfSections(UICollectionView collectionView)
            {
                return 1;
            }

            public override nint GetItemsCount(UICollectionView collectionView, nint section)
            {
                return this.Images.Count;
            }

            public override UICollectionViewCell GetCell(UICollectionView collectionView, NSIndexPath indexPath)
            {
                var itemCell = (CarouselViewCell)collectionView.DequeueReusableCell(CarouselCellId, indexPath);
                itemCell.ImageName = this.Images[indexPath.Row];
                return itemCell;
            }
        }

        public class CarouselCollectionViewLayout : UICollectionViewFlowLayout
        {
            public CarouselCollectionViewLayout()
            {
                ItemSize = new CGSize(UIHelpers.GetStandardImageWidth(), UIHelpers.GetStandardImageHeight());
                ScrollDirection = UICollectionViewScrollDirection.Horizontal;
                MinimumLineSpacing = 0.0f;
            }
        }

        private class CarouselDecorationView : UICollectionReusableView
        {
            [Export("initWithFrame:")]
            public CarouselDecorationView(CGRect frame) : base(frame)
            {
                BackgroundColor = UIColor.Clear;
            }
        }

        private class CarouselCollectionViewDelegate : UICollectionViewDelegateFlowLayout
        {
            public override bool ShouldHighlightItem(UICollectionView collectionView, NSIndexPath indexPath)
            {
                return false;
            }

            public override bool CanPerformAction(UICollectionView collectionView, Selector action, NSIndexPath indexPath, NSObject sender)
            {
                return true;
            }

            public override void PerformAction(UICollectionView collectionView, Selector action, NSIndexPath indexPath, NSObject sender)
            {
                //TODO: Open GalleryViewController!
                var selectedIndex = indexPath.Item;
            }

            public override CGSize GetSizeForItem(UICollectionView collectionView, UICollectionViewLayout layout, NSIndexPath indexPath)
            {
                return new CGSize(UIHelpers.GetStandardImageWidth(), UIHelpers.GetStandardImageHeight());
            }
        }
    }    
}