using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Text.Method;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Framework.Helpers;
using Framework.Models;
using Newtonsoft.Json;
using System;
using AndroidX.AppCompat.Widget;
using static Framework.Common.Enums;
using Hotel.Integrated.Droid.Helpers;
using System.Threading.Tasks;
using Xamarin.Essentials;
using System.Net.Http;
using System.Text;
using Google.Android.Material.Snackbar;
using Hotel.Integrated.Droid.CustomViews;
using Android.Content;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(ParentActivity = typeof(ComplaintsMonitorActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class ComplaintRespondMonitorActivity : AbstractActivity
    {      
        private Complaint Complaint { get; set; }
        private TextView ComplaintTextView { get; set; }
        private AppCompatEditText replyEditText { get; set; }
        private Button ignoreButton { get; set; }
        private ProgressBar ignoreProgressBar { get; set; }
        private Button replyButton { get; set; }
        private ProgressBar preplyProgressBar { get; set; }
        private ClickRegulator ComplaintRespondClickRegulator { get; set; }
        private CustomAlertDialog ComplaintRespondDialog { get; set; }

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_complaint_respond_monitor);

            if (this.SupportActionBar == null)
                return;

            this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
            this.SupportActionBar.SetDisplayShowHomeEnabled(true);

            this.SupportActionBar.SetDisplayShowCustomEnabled(true);
            this.SupportActionBar.SetDisplayShowTitleEnabled(false);

            View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);
            TextView titleBarTextView = titleBarView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);

            if (titleBarView == null || titleBarTextView == null)
                return;

            titleBarTextView.Text = "Complaint Respond";
            this.SupportActionBar.CustomView = titleBarView;
        }

        public void Init()
        {
            string complaintModel;
            if ((complaintModel = this.Intent?.GetStringExtra("complaintModel")) != null)
            {
                this.Complaint = JsonConvert.DeserializeObject<Complaint>(complaintModel);
            }
            else
            {
                Finish();
            }

            this.ParentView = FindViewById<ConstraintLayout>(Resource.Id.activity_complaint_respond_constraint_layout);
            this.ComplaintTextView = FindViewById<TextView>(Resource.Id.activity_complaint_respond_complaint_textview);
            this.replyEditText = FindViewById<AppCompatEditText>(Resource.Id.activity_complaint_respond_complaint_reply_edittext);
            this.ignoreButton = FindViewById<Button>(Resource.Id.activity_complaint_respond_ignore_button);
            this.ignoreProgressBar = FindViewById<ProgressBar>(Resource.Id.activity_complaint_respond_ignore_progressbar);
            this.replyButton = FindViewById<Button>(Resource.Id.activity_complaint_respond_reply_button);
            this.preplyProgressBar = FindViewById<ProgressBar>(Resource.Id.activity_complaint_respond_reply_progressbar);

            if (this.ParentView == null || this.ComplaintTextView == null || this.replyEditText == null ||
                this.ignoreButton == null || this.ignoreProgressBar == null ||
                this.replyButton == null || this.preplyProgressBar == null)
                return;

            this.ComplaintTextView.MovementMethod = new ScrollingMovementMethod();

            BindSubscriptions();
            InitFlow();
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            existingExtras.PutString("complaintModel", JsonConvert.SerializeObject(this.Complaint));
            this.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private void InitFlow()
        {
            this.ComplaintTextView.Text = this.Complaint.Message;

            ComplaintStatus status = (ComplaintStatus)Enum.Parse(typeof(ComplaintStatus), this.Complaint.Status);

            switch (status)
            {
                case ComplaintStatus.New:
                    {
                        break;
                    }
                case ComplaintStatus.Ignored:
                    {
                        this.replyButton.Enabled = false;
                        this.ignoreButton.Enabled = false;
                        UIHelper.ShowSnackBar(this, $"Complaint is {status.GetDisplayText()}", Snackbar.LengthShort);
                        break;
                    }
                case ComplaintStatus.Replied:
                    {
                        this.replyButton.Enabled = false;
                        this.ignoreButton.Enabled = false;
                        this.replyEditText.Text = this.Complaint.Reply;
                        this.replyEditText.Enabled = false;
                        UIHelper.ShowSnackBar(this, $"Complaint is {status.GetDisplayText()}", Snackbar.LengthShort);
                        break;
                    }
            }
        }

        public void HandleComplaintRespond(string message, ComplaintResponse complaintResponse)
        {
            this.Complaint.Status = complaintResponse.Status;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (!UIHelper.IsActivityVisible(this))
                    return;

                this.preplyProgressBar.Visibility = ViewStates.Gone;
                this.ignoreProgressBar.Visibility = ViewStates.Gone;

                if (!string.IsNullOrEmpty(message))
                {
                    this.ComplaintRespondClickRegulator.Reset(nameof(ComplaintRespondMonitorActivity));
                    UIHelper.ShowSnackBar(this, message, Snackbar.LengthShort);
                    return;
                }
                else
                {
                    this.ComplaintRespondDialog = new CustomAlertDialog(this, $"Copmlaint {((Framework.Common.Enums.ComplaintStatus)Enum.Parse(typeof(Framework.Common.Enums.ComplaintStatus), complaintResponse.Status)).GetDisplayText()}", cancelAnimation: false);
                    this.ComplaintRespondDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new CopmlaintRespondDialogListener(this));
                    this.ComplaintRespondDialog.SetCancelable(false);
                    this.ComplaintRespondDialog.SetAnimationAndPlay("requested_service_accepted.json");

                    this.ComplaintRespondDialog.Show();
                }
            });
        }

        public void CopmlaintRespondDialogSelection()
        {
            Finish();
        }

        private void BindSubscriptions()
        {
            this.ComplaintRespondClickRegulator = new ClickRegulator();

            this.ignoreButton.Click += IgnoreButton_Click;
            this.replyButton.Click += ReplyButton_Click;
        }

        private async void ReplyButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.replyEditText.Text))
                return;

            if (this.ComplaintRespondClickRegulator.GetAndSet(nameof(ComplaintRespondMonitorActivity)))
                return;

            this.preplyProgressBar.Visibility = ViewStates.Visible;

            ComplaintResponse complaintResponse = new ComplaintResponse { ComplaintId = this.Complaint.Id, Reply = this.replyEditText.Text, Status = ComplaintStatus.Replied.ToString() };

            await Task.Run(async () =>
            {
                Tuple<string, ComplaintResponse> result = await ComplaintRespond(complaintResponse);
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleComplaintRespond(result.Item1, result.Item2);
                });
            });
        }

        private async void IgnoreButton_Click(object sender, EventArgs e)
        {
            if (this.ComplaintRespondClickRegulator.GetAndSet(nameof(ComplaintRespondMonitorActivity)))
                return;

            this.ignoreProgressBar.Visibility = ViewStates.Visible;

            ComplaintResponse complaintResponse = new ComplaintResponse { ComplaintId = this.Complaint.Id, Status = ComplaintStatus.Ignored.ToString() };

            await Task.Run(async () =>
            {
                Tuple<string, ComplaintResponse> result = await ComplaintRespond(complaintResponse);
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleComplaintRespond(result.Item1, result.Item2);
                });
            });
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        public void DisposeSubscriptions()
        {
            this.ComplaintRespondClickRegulator?.Dispose();
            this.ComplaintRespondClickRegulator = null;

            this.ignoreButton.Click -= IgnoreButton_Click;
            this.replyButton.Click -= ReplyButton_Click;

            this.ComplaintRespondDialog?.Dismiss();
            this.ComplaintRespondDialog = null;
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        private async Task<Tuple<string, ComplaintResponse>> ComplaintRespond(ComplaintResponse complaintResponse)
        {
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                string partnerToken = await SecureStorage.GetAsync("PartnerToken");
                httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

                string jsonContent = JsonConvert.SerializeObject(complaintResponse);
                StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage result = await httpClient.PostAsync(Urls.GetPostRespondToCompaintUrl(), content);

                if (!result.IsSuccessStatusCode)
                    throw new Exception();
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = this.GetString(Resource.String.no_internet_error);
                }
                //Any other error
                else
                {
                    message = this.GetString(Resource.String.general_error);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<string, ComplaintResponse>(message, complaintResponse);

        }

        private class CopmlaintRespondDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
        {
            private WeakReference<ComplaintRespondMonitorActivity> weakActivity;

            public CopmlaintRespondDialogListener(ComplaintRespondMonitorActivity activity)
            {
                this.weakActivity = new WeakReference<ComplaintRespondMonitorActivity>(activity);
            }

            public void OnClick(IDialogInterface dialog, int which)
            {
                this.weakActivity.TryGetTarget(out ComplaintRespondMonitorActivity activity);
                activity?.CopmlaintRespondDialogSelection();
            }
        }
    }
}