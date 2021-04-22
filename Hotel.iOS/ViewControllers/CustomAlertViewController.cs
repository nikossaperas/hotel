using System;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using Airbnb.Lottie;
using Hotel.iOS.Helpers;
using UIKit;
using Hotel.iOS.Interfaces;
using Framework.Common;

namespace Hotel.iOS
{
    public partial class CustomAlertViewController : UIViewController, IDisposableViewController
    {
        private IOnClickListener ClickListener { get; set; }
        private IDisposable PositiveClickObservable { get; set; }
        private IDisposable NegativeClickObservable { get; set; }

        private LOTAnimationView AnimationView { get; set; }
        private string AnimationName { get; set; }

        public CustomAlertViewController(IntPtr handle) : base(handle)
        {
        }

        public static CustomAlertViewController Create()
        {
            if (!(UIStoryboard.FromName(iOSEnums.Storyboards.Main.ToString(), null).InstantiateViewController(iOSEnums.Controllers.CustomAlertViewController.ToString()) is CustomAlertViewController customAlertViewController))
                return null;

            customAlertViewController.ModalPresentationStyle = UIModalPresentationStyle.OverCurrentContext;
            customAlertViewController.ModalTransitionStyle = UIModalTransitionStyle.CrossDissolve;
            customAlertViewController.View.BackgroundColor = UIColor.Black.ColorWithAlpha((nfloat)0.75);

            return customAlertViewController;
        }

        public override void ViewDidLoad()
        {
            base.ViewDidLoad();
            Initialize();
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            BindSubscriptions();
        }

        private void Initialize()
        {

        }

        public void Activated()
        {
            BindSubscriptions();
        }

        private void BindSubscriptions()
        {
            this.PositiveClickObservable = Observable.FromEventPattern(
                    handler => this.CustomAlertUIBottonPositive.TouchUpInside += handler,
                    handler => this.CustomAlertUIBottonPositive.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) =>
                {
                    this.ClickListener?.OnClick("DISCARD");
                    this.DismissViewController(true, null);
                });


            this.NegativeClickObservable = Observable.FromEventPattern(
                    handler => this.CustomAlertUIButtonNegative.TouchUpInside += handler,
                    handler => this.CustomAlertUIButtonNegative.TouchUpInside -= handler)
                .Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
                .SelectMany(x => x.Take(1))
                .SubscribeOn(TaskPoolScheduler.Default)
                .ObserveOn(SynchronizationContext.Current)
                .Subscribe(onNext: (obj) =>
                {
                    this.ClickListener?.OnClick("KEEP");
                    this.DismissViewController(true, null);
                });
        }

        public void DeActivated()
        {
            DisposeSubscriptions();
        }

        private void DisposeSubscriptions()
        {
            this.ClickListener = null;
            this.PositiveClickObservable?.Dispose();
            this.NegativeClickObservable?.Dispose();
            this.AnimationView?.Stop();
            this.AnimationView?.RemoveFromSuperview();
        }

        public override void ViewDidDisappear(bool animated)
        {
            base.ViewDidDisappear(animated);
            DisposeSubscriptions();
        }

        public void Show(string message, string postiveButtonText = null, string negativeButtonText = null,string animationName = null, IOnClickListener clickListener = null, bool cancelAnimation = false)
        {
            this.ClickListener = clickListener;
            this.AnimationName = animationName;
            this.AnimationView = null;

            var currentNavigationController = UIHelpers.GetCurrentNavigationController();

            if (currentNavigationController == null)
                return;

            currentNavigationController.PresentViewController(this, true, null);

            this.CustomAlertUILabel.Text = message;

            if (string.IsNullOrEmpty(postiveButtonText))
            {
                this.CustomAlertUIBottonPositive.Hidden = true;
            }
            else
            {
                this.CustomAlertUIBottonPositive.Hidden = false;
                this.CustomAlertUIBottonPositive.SetTitle(postiveButtonText, UIControlState.Normal);
            }

            if (string.IsNullOrEmpty(negativeButtonText))
            {
                this.CustomAlertUIButtonNegative.Hidden = true;
            }
            else
            {
                this.CustomAlertUIButtonNegative.Hidden = false;
                this.CustomAlertUIButtonNegative.SetTitle(negativeButtonText, UIControlState.Normal);
            }

            if (!string.IsNullOrEmpty(this.AnimationName))
            {
                this.AnimationView = LOTAnimationView.AnimationNamed(this.AnimationName);
                this.AnimationView.ContentMode = UIViewContentMode.ScaleAspectFill;
                this.AnimationView.LoopAnimation = true;
                this.AnimationView.Frame = new CoreGraphics.CGRect(0, 0, this.CustomAlertImageWrapperUIView.Frame.Width, this.CustomAlertImageWrapperUIView.Frame.Height);
                this.CustomAlertImageWrapperUIView.AddSubview(this.AnimationView);

                if (cancelAnimation)
                {
                    this.AnimationView.AnimationProgress = 0;
                    this.AnimationView.Stop();
                }
                else
                {
                    if (!this.AnimationView.IsAnimationPlaying)
                    {
                        this.AnimationView.AnimationProgress = 0;
                        this.AnimationView.Play();
                    }
                }
            }
        }

        public void SetMessageAndAnimation(string message, bool cancelAnimation = false)
        {
            this.CustomAlertUILabel.Text = message;
            if (cancelAnimation)
            {
                this.AnimationView.AnimationProgress = 0;
                this.AnimationView.Stop();
            }
        }

        public void SetMessagePositiveButtonTextAnimationAndListener(string message, string positiveButtonText, bool cancelAnimation, IOnClickListener listener)
        {
            this.CustomAlertUILabel.Text = message;
            this.CustomAlertUIBottonPositive.SetTitle(positiveButtonText, UIControlState.Normal);

            if (cancelAnimation)
            {
                this.AnimationView.AnimationProgress = 0;
                this.AnimationView.Stop();
            }
            this.ClickListener = listener;
        }

        public void SetAnimationAndPlay(string lottieFileName)
        {
            this.AnimationView.Stop();
            this.AnimationView.SetAnimationNamed(lottieFileName);
            this.AnimationView.AnimationProgress = 0f;
            this.AnimationView.AnimationSpeed = 2;
            this.AnimationView.Play();            
        }

        public void SetNegativeButtonText(string buttonText)
        {
            if (string.IsNullOrEmpty(buttonText))
            {
                this.CustomAlertUIButtonNegative.Hidden = true;
            }
            else
            {
                this.CustomAlertUIButtonNegative.Hidden = false;
                this.CustomAlertUIButtonNegative.SetTitle(buttonText, UIControlState.Normal);
            }
        }

        public void SetPositiveButtonText(string buttonText)
        {
            if (string.IsNullOrEmpty(buttonText))
            {
                this.CustomAlertUIBottonPositive.Hidden = true;
            }
            else
            {
                this.CustomAlertUIBottonPositive.Hidden = false;
                this.CustomAlertUIBottonPositive.SetTitle(buttonText, UIControlState.Normal);
            }            
        }

        protected override void Dispose(bool disposing)
        {
            this.AnimationView?.Dispose();
            base.Dispose(disposing);
        }

        public override void DismissViewController(bool animated, Action completionHandler)
        {
            this.ClickListener = null;
            this.PositiveClickObservable?.Dispose();
            this.NegativeClickObservable?.Dispose();
            this.AnimationView?.Stop();
            this.AnimationView?.RemoveFromSuperview();
            base.DismissViewController(animated, completionHandler);
        }
    }
}