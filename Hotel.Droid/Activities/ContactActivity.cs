using System;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.App;
using Android.Content.PM;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Hotel.Droid.Helpers;
using Framework.Common;
using Android.Views.InputMethods;
using System.Threading.Tasks;
using Hotel.Droid.Services;
using Xamarin.Essentials;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ContactActivity : AbstractActivity
	{
		private ConstraintLayout phoneConstraint;
		private ConstraintLayout mailConstraint;
		private ConstraintLayout complaintsConstraint;
		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_contact);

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

			titleBarTextView.TextFormatted = UIHelper.GetSpannableWithFontForString(this, Constants.HotelName);
			this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			this.phoneConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.contact_phone_constraint);
			this.mailConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.contact_mail_constraint);
			this.complaintsConstraint = this.FindViewById<ConstraintLayout>(Resource.Id.contact_complaints_constraint);

			if (phoneConstraint == null || mailConstraint == null || this.complaintsConstraint == null)
				return;

			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{
			HideKeyboard();

			_ = Task.Run(async () =>
			{

				bool validReservation = await ServicesProvider.Account.ValidReservation();
				bool isCurrentDateBeforeCheckOutDate = await ServicesProvider.Account.IsCurrentDateBeforeCheckOutDate();

				if (validReservation && isCurrentDateBeforeCheckOutDate)
				{
					MainThread.BeginInvokeOnMainThread(() =>
					{
						if (!UIHelper.IsActivityVisible(this))
							return;

						this.complaintsConstraint.Visibility = ViewStates.Visible;

					});
				}
				else
				{
					MainThread.BeginInvokeOnMainThread(() =>
					{
						if (!UIHelper.IsActivityVisible(this))
							return;

						this.complaintsConstraint.Visibility = ViewStates.Invisible;

					});
				}
			});
		}

		private void HideKeyboard()
		{
			//Hide the keyboard		
			var windowtoken = this.ParentView?.WindowToken;
			if (windowtoken == null)
				return;

			InputMethodManager imm = (InputMethodManager)(this).GetSystemService(Context.InputMethodService);
			imm?.HideSoftInputFromWindow(windowtoken, HideSoftInputFlags.None);
		}

		private void BindSubscriptions()
		{
			phoneConstraint.Click += PhoneConstraint_Click;
			mailConstraint.Click += MailConstraint_Click;
			complaintsConstraint.Click += ComplaintsButton_Click;
		}

		private void MailConstraint_Click(object sender, EventArgs e)
		{
			Intent emailIntent = new Intent(Intent.ActionSendto, Android.Net.Uri.FromParts("mailto", Constants.MailTo, null));
			emailIntent.PutExtra(Intent.ExtraSubject, "Subject");
			emailIntent.PutExtra(Intent.ExtraText, "Body");
			StartActivity(Intent.CreateChooser(emailIntent, "Send email..."));
		}

		private void PhoneConstraint_Click(object sender, EventArgs e)
		{
			Intent i = new Intent(Intent.ActionDial, Android.Net.Uri.Parse("tel:" + Constants.ContactPhone));
			StartActivity(i);
		}

		private void ComplaintsButton_Click(object sender, EventArgs e)
		{
			Intent complaintsActivityIntent = new Intent(Application.Context, typeof(ComplaintsActivity));
			this.StartActivity(complaintsActivityIntent);
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			phoneConstraint.Click -= PhoneConstraint_Click;
			mailConstraint.Click -= MailConstraint_Click;
			complaintsConstraint.Click -= ComplaintsButton_Click;
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}
	}
}