using System;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using Com.Airbnb.Lottie;

namespace Hotel.Droid.CustomViews
{
    public class TransferReqeustPopUpDialog : Dialog
    {
        private Button OKButton { get; set; }
        private TextView PassengersTextView { get; set; }
        private AppCompatImageView PassengersAdd { get; set; }
        private AppCompatImageView PassengersRemove { get; set; }
        private AppCompatImageView LaguageAdd { get; set; }
        private AppCompatImageView LaguageRemove { get; set; }
        private TextView LaguageTextView { get; set; }
        private IDialogInterfaceOnClickListener ClickListener;

        public TransferReqeustPopUpDialog(Context context, IDialogInterfaceOnClickListener clickListener) : base(context)
        {
            this.ClickListener = clickListener;
        }

        public TransferReqeustPopUpDialog(Context context, int themeResId) : base(context, themeResId)
        {
        }

        protected TransferReqeustPopUpDialog(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
        {
        }

        protected TransferReqeustPopUpDialog(Context context, bool cancelable, EventHandler cancelHandler) : base(context, cancelable, cancelHandler)
        {
        }

        protected TransferReqeustPopUpDialog(Context context, bool cancelable, IDialogInterfaceOnCancelListener cancelListener) : base(context, cancelable, cancelListener)
        {

        }

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            RequestWindowFeature((int)Android.Views.WindowFeatures.NoTitle);
            SetContentView(Resource.Layout.dialog_transferrequestpopup);

            Init();
            BindSubscriptions();
        }

        private void Init()
        {
            this.OKButton = FindViewById<Button>(Resource.Id.dialog_transferrequestpopup_ok_button);

            this.PassengersTextView = FindViewById<TextView>(Resource.Id.dialog_transferrequestpopup_passengers_count_textview);
            this.PassengersAdd = FindViewById<AppCompatImageView>(Resource.Id.dialog_transferrequestpopup_passengers_add_image_view);
            this.PassengersRemove = FindViewById<AppCompatImageView>(Resource.Id.dialog_transferrequestpopup_passengers_remove_image_view);

            this.LaguageAdd = FindViewById<AppCompatImageView>(Resource.Id.dialog_transferrequestpopup_laguage_add_image_view);
            this.LaguageRemove = FindViewById<AppCompatImageView>(Resource.Id.dialog_transferrequestpopup_laguage_remove_image_view);
            this.LaguageTextView = FindViewById<TextView>(Resource.Id.dialog_transferrequestpopup_laguage_count_textview);

            if (this.OKButton == null ||
                 this.PassengersTextView == null || this.PassengersAdd == null || this.PassengersRemove == null ||
                this.LaguageTextView == null || this.LaguageAdd == null || this.LaguageRemove == null)
                return;
        }

        private void BindSubscriptions()
        {
            this.OKButton.Click += OKButton_Click;
            this.PassengersAdd.Click += PassengersAdd_Click;
            this.PassengersRemove.Click += PassengersRemove_Click;
            this.LaguageAdd.Click += LaguageAdd_Click;
            this.LaguageRemove.Click += LaguageRemove_Click;
            this.SetOnDismissListener(new TransferReqeustPopUpDialogDismissListener(this));
        }

        private void LaguageRemove_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void LaguageAdd_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void PassengersRemove_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void PassengersAdd_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void OKButton_Click(object sender, EventArgs e)
        {
            this.ClickListener?.OnClick(this, default);
        }

        private void DisposeSubscriptions()
        {
            this.OKButton.Click -= OKButton_Click;
            this.PassengersAdd.Click -= PassengersAdd_Click;
            this.PassengersRemove.Click -= PassengersRemove_Click;
            this.LaguageAdd.Click -= LaguageAdd_Click;
            this.LaguageRemove.Click -= LaguageRemove_Click;
        }

        public int GetPassengersCount()
        {
            return int.Parse(this.PassengersTextView.Text);
        }

        public int GetLaguageCount()
        {
            return int.Parse(this.LaguageTextView.Text);
        }

        private class TransferReqeustPopUpDialogDismissListener : Java.Lang.Object, IDialogInterfaceOnDismissListener
        {
            private WeakReference<TransferReqeustPopUpDialog> weakTransferReqeustPopUpDialog;

            public TransferReqeustPopUpDialogDismissListener(TransferReqeustPopUpDialog transferReqeustPopUpDialog)
            {
                this.weakTransferReqeustPopUpDialog = new WeakReference<TransferReqeustPopUpDialog>(transferReqeustPopUpDialog);
            }

            public void OnDismiss(IDialogInterface dialog)
            {
                if (this.weakTransferReqeustPopUpDialog.TryGetTarget(out TransferReqeustPopUpDialog transferReqeustPopUpDialog))
                {
                    transferReqeustPopUpDialog.DisposeSubscriptions();
                }
            }
        }
    }
}

