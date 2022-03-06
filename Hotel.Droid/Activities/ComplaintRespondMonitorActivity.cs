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

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(ComplaintsMonitorActivity), WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ComplaintRespondMonitorActivity : AbstractActivity
	{
		private ComplaintRespondTask complaintRespondTask;
		private Complaint Complaint { get; set; }
		private TextView ComplaintTextView { get; set; }
		private AppCompatEditText replyEditText { get; set; }
		private Button ignoreButton { get; set; }
		private ProgressBar ignoreProgressBar { get; set; }
		private Button replyButton { get; set; }
		private ProgressBar preplyProgressBar { get; set; }
		private ClickRegulator ComplaintRespondClickRegulator { get;set;}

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

		}

		public void HandleComplaintRespond(string message)
		{
			if (!string.IsNullOrEmpty(message))
			{
				//TODO:Show Snackbar with message!
				this.ComplaintRespondClickRegulator.Reset(nameof(ComplaintRespondMonitorActivity));
				return;
			}

			//TODO: Show confirmation dialog, which on ok will Finish the activity!
		}

		private void BindSubscriptions()
		{
			this.ComplaintRespondClickRegulator = new ClickRegulator();

			this.ignoreButton.Click += IgnoreButton_Click;
			this.replyButton.Click += ReplyButton_Click;
		}

		private void ReplyButton_Click(object sender, EventArgs e)
		{
			if (this.ComplaintRespondClickRegulator.GetAndSet(nameof(ComplaintRespondMonitorActivity)))
				return;
			
			//TODO:Why complaintId below is string?
			ComplaintResponse response = new ComplaintResponse { ComplaintId = int.Parse(this.Complaint.Id), Reply = this.replyEditText.Text, Status = ComplaintStatus.Replied.ToString() };

			this.complaintRespondTask = new ComplaintRespondTask(this,response);
			this.complaintRespondTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void IgnoreButton_Click(object sender, EventArgs e)
		{
			if(this.ComplaintRespondClickRegulator.GetAndSet(nameof(ComplaintRespondMonitorActivity))) 
				return;

			ComplaintResponse response = new ComplaintResponse {ComplaintId = int.Parse(this.Complaint.Id), Status = ComplaintStatus.Ignored.ToString()};

			this.complaintRespondTask = new ComplaintRespondTask(this, response);
			this.complaintRespondTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public void DisposeSubscriptions()
		{
			this.complaintRespondTask?.Cancel(true);
			this.complaintRespondTask = null;

			this.ComplaintRespondClickRegulator?.Dispose();
			this.ComplaintRespondClickRegulator = null;

			this.ignoreButton.Click -= IgnoreButton_Click; 
			this.replyButton.Click -= ReplyButton_Click;
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		private class ComplaintRespondTask : AsyncTask
		{
			private WeakReference<ComplaintRespondMonitorActivity> weakActivity;
			private string Message;
			private ComplaintResponse Response;

			public ComplaintRespondTask(ComplaintRespondMonitorActivity activity, ComplaintResponse response)
			{
				this.weakActivity = new WeakReference<ComplaintRespondMonitorActivity>(activity);
				this.Response = response;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				//TODO:Move on from here! Make the request!
				return null;
			}
		
			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakActivity.TryGetTarget(out ComplaintRespondMonitorActivity activity);
				activity?.HandleComplaintRespond(this.Message);
			}
		}
	}
}