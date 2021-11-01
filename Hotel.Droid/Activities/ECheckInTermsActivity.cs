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
using Hotel.Droid.CustomViews;
using AndroidX.AppCompat.Widget;
using Hotel.Droid.Services;
using Android.Graphics;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Android.Text.Method;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ECheckInTermsActivity : AbstractActivity
	{
		private Button goToStep2Button;
		private Button signButton;
		private AppCompatImageView signratureImageview;
		private TextView termsTextView;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_echeckin_terms);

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
			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_echeckin_terms_constraint_layout);
			this.goToStep2Button = this.FindViewById<Button>(Resource.Id.activity_echeckin_terms_gotosteptwo_button);
			this.signButton = this.FindViewById<Button>(Resource.Id.activity_echeckin_terms_sign_button);
			this.signratureImageview = this.FindViewById<AppCompatImageView>(Resource.Id.activity_echeckin_terms_signature_image_view);
			this.termsTextView = this.FindViewById<TextView>(Resource.Id.activity_echeckin_terms_termsofservice_textview);

			if (this.goToStep2Button == null || this.signButton == null || 
				this.ParentView ==null || this.signratureImageview == null || this.termsTextView == null)
				return;

			this.termsTextView.MovementMethod = new ScrollingMovementMethod();

			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{
			var signatureByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[];
			if (signatureByteArray == null)
			{
				this.signButton.SetBackgroundColor(Color.ParseColor(this.GetString(Resource.Color.colorPrimaryDark)));
				this.signButton.Text = "Sign";
				this.signButton.Enabled = true;

				this.goToStep2Button.SetBackgroundColor(Color.ParseColor(this.GetString(Resource.Color.colorPrimaryLight)));
				this.goToStep2Button.Enabled = false;

				this.signratureImageview.Visibility = ViewStates.Invisible;
			}
			else
			{
				this.signButton.SetBackgroundColor(Color.ParseColor(this.GetString(Resource.Color.colorGreen)));
				this.signButton.Text = "Signed";
				this.signButton.Enabled = false;

				this.signratureImageview.Visibility = ViewStates.Visible;

				Task.Run(async () =>
				{
					Bitmap bitmap = await BitmapFactory.DecodeByteArrayAsync(signatureByteArray, 0, signatureByteArray.Length);

					MainThread.BeginInvokeOnMainThread(() =>
					{
						this.signratureImageview.SetImageBitmap(bitmap);
						this.goToStep2Button.SetBackgroundColor(Color.ParseColor(this.GetString(Resource.Color.colorPrimaryDark)));
						this.goToStep2Button.Enabled = true;
					});
				});
			}
		}

		private void BindSubscriptions()
		{
			if(ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") == null)
              this.signButton.Click += SignButton_Click;
			else
              this.goToStep2Button.Click += GoToStep2Button_Click;
		}

		private void GoToStep2Button_Click(object sender, EventArgs e)
		{
			//GoToECheckInIdentificationDocumentActivity
			Intent eCheckInIdentificationDocumentActivity = new Intent(Android.App.Application.Context, typeof(ECheckInIdentificationDocumentActivity));
			this.StartActivity(eCheckInIdentificationDocumentActivity);
		}

		private void SignButton_Click(object sender, EventArgs e)
		{
			//GoToECheckInSignActivity
			Intent eCheckInSignActivity = new Intent(Android.App.Application.Context, typeof(ECheckInSignActivity));
			this.StartActivity(eCheckInSignActivity);
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			this.signButton.Click -= SignButton_Click;
			this.goToStep2Button.Click -= GoToStep2Button_Click;
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnDestroy()
		{	
			ServicesProvider.StaticDataHolder.AddStaticObject("ECheckInSignature",null);
			base.OnDestroy();
		}

		public override bool OnOptionsItemSelected(IMenuItem item)
		{
			if (item.ItemId == Android.Resource.Id.Home)
			{
				OnBackPressed();
				return true;
			}
			else
			{
				return base.OnOptionsItemSelected(item);
			}
		}
	}
}