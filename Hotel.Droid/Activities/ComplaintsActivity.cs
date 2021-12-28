using System;
using Android.OS;
using Android.Views;
using Android.App;
using Android.Content.PM;
using Android.Widget;
using Hotel.Droid.Helpers;
using AndroidX.AppCompat.Widget;
using Android.Text.Method;
using Android.Views.InputMethods;
using Android.Content;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ComplaintsActivity : AbstractActivity
	{
		private AppCompatEditText complaintsEditText;
		private Button complaintsSubmitButton;
		private ProgressBar complaintsSubmitProrgessBar;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_complaints);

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

			titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, "Complaints");
			this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			this.complaintsEditText = this.FindViewById<AppCompatEditText>(Resource.Id.activity_complaints_edittext);
			this.complaintsSubmitButton = this.FindViewById<Button>(Resource.Id.activity_complaints_submit_complaints_button);
			this.complaintsSubmitProrgessBar = this.FindViewById<ProgressBar>(Resource.Id.activity_complaints_submit_progressbar);

			if (this.complaintsEditText == null || this.complaintsSubmitButton == null || this.complaintsSubmitProrgessBar == null)
				return;

			this.complaintsEditText.VerticalScrollBarEnabled = true;
			this.complaintsEditText.MovementMethod = new ScrollingMovementMethod();
			this.complaintsEditText.RequestFocus();

			BindSubscriptions();			
		}

		private void BindSubscriptions()
		{
			this.complaintsSubmitButton.Click += ComplaintsSubmitButton_Click;
		}

		private void ComplaintsSubmitButton_Click(object sender, EventArgs e)
		{
			 //TODO: Move on from here!
		}

		protected override void OnResume()
		{
			Init();
			ShowKeyboard();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			this.complaintsSubmitButton.Click -= ComplaintsSubmitButton_Click;			
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();			
			base.OnStop();
		}		 

		private void ShowKeyboard()
		{
			//Show Keyboard
			InputMethodManager imm = (InputMethodManager)(this).GetSystemService(Context.InputMethodService);
			imm?.ToggleSoftInput(ShowFlags.Implicit, HideSoftInputFlags.None);
		}
	}
}