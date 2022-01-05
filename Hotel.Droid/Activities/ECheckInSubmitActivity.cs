using System;
using Android.OS;
using Android.Views;
using Android.App;
using Android.Content.PM;
using Android.Widget;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using System.Threading.Tasks;
using Hotel.Droid.Helpers;
using Xamarin.Essentials;
using Framework.Helpers;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.AppCompat.Widget;
using Android.Graphics;
using Android.Text.Method;
using Google.Android.Material.Snackbar;
using Hotel.Droid.CustomViews;
using Android.Content;
using AndroidX.Work;
using Hotel.Droid.Workers;
using System.Collections.Generic;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ECheckInSubmitActivity : AbstractActivity
	{
		private Button SubmitButton;
		private TextView TermsOfServiceTextView;
		private AppCompatImageView IdentificationDocumentImageView;
		private AppCompatImageView SignatureImageView;
		private Snackbar MessageSnackBar { get; set; }
		private CustomAlertDialog ECheckInSubmitDialog;
		private ClickRegulator SubmitButtonRegulator;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_echeckin_submit);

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

			this.SupportActionBar.CustomView = titleBarView;
		}

		public void Init()
		{
			bool isECheckInUploadComplted = ServicesProvider.ECheckInService.IsECheckinServiceUploadCompleted();
			if (isECheckInUploadComplted)
				Finish();

			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = "E-CheckIn";

			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_echeckIn_submit_constraint_layout);
			this.SubmitButton = this.FindViewById<Button>(Resource.Id.activity_echeckIn_submit_send_button);
			this.TermsOfServiceTextView = this.FindViewById<TextView>(Resource.Id.activity_echeckin_submit_termsofservice_textview);
			this.IdentificationDocumentImageView = this.FindViewById<AppCompatImageView>(Resource.Id.activity_echeckIn_identification_document_photo);
			this.SignatureImageView = this.FindViewById<AppCompatImageView>(Resource.Id.activity_echeckin_submit_signature_image_view);

			if (this.ParentView == null || this.SubmitButton == null ||
				this.TermsOfServiceTextView == null || this.IdentificationDocumentImageView == null ||
				this.SignatureImageView == null)
				return;

			string echeckInDocumentsUploading = this.Intent?.GetStringExtra("EcheckInDocumentsUploading");
			if (!string.IsNullOrEmpty(echeckInDocumentsUploading) && echeckInDocumentsUploading == Boolean.TrueString)
				this.SubmitButton.Enabled = false;

			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{
			byte[] signatureByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[];
			byte[] identificationDocumentByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInIdentificationDocument") as byte[];

			if (signatureByteArray == null || identificationDocumentByteArray == null)
				Finish();
			else
			{
				this.TermsOfServiceTextView.TextFormatted = DroidUtils.FromHtml(GetString(Resource.String.HotelTermsOfSerice));
				this.TermsOfServiceTextView.MovementMethod = new ScrollingMovementMethod();

				//EcheckInDocumentsUploading

				Task.Run(async () =>
				{
					Bitmap identificationDocumentBitmap = await BitmapFactory.DecodeByteArrayAsync(identificationDocumentByteArray, 0, identificationDocumentByteArray.Length);
					Bitmap signatureBitmap = await BitmapFactory.DecodeByteArrayAsync(signatureByteArray, 0, signatureByteArray.Length);

					MainThread.BeginInvokeOnMainThread(() =>
					{
						this.IdentificationDocumentImageView.SetImageBitmap(identificationDocumentBitmap);
						this.SignatureImageView.SetImageBitmap(signatureBitmap);
					});
				});
			}
		}

		private void BindSubscriptions()
		{
			this.SubmitButtonRegulator = new ClickRegulator();
			this.SubmitButton.Click += SubmitButton_Click;
		}

		private async void SubmitButton_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.SubmitButtonRegulator.GetAndSet(nameof(SubmitButton_Click)))
					return;

				this.SubmitButton.Enabled = false;

				ServicesProvider.ECheckInService.CompleteECheckInUplaod();

				StartUploadingProcess(await SecureStorage.GetAsync("ServerAPIToken"),
											await ServicesProvider.FirebaseClient.GetIdToken(),
											(await SecureStorage.GetAsync("ReservationCode")).ToString(),
											ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[],
											ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInIdentificationDocument") as byte[],
											HotelApplication.Instance.InstallationId);

				this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Your documents are uploading.You will be notified when completed.", Snackbar.LengthIndefinite);
				this.MessageSnackBar.SetAction(GetString(Resource.String.OK), new ECheckInSubmitDialogListener(this));
				this.MessageSnackBar.SetActionTextColor(Color.White);
				this.MessageSnackBar.Show();				 
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		private void StartUploadingProcess(string serverAPIToken,string firebaseUserToken,string reservationCode,byte[] eCheckInSignature,byte[] eCheckInIdentificationDocument,string installationId)
		{
			try
			{
				ServicesProvider.Cache.Set("ServerAPIToken",serverAPIToken,TimeSpan.FromHours(24));
				ServicesProvider.Cache.Set("FirebaseUserToken", firebaseUserToken, TimeSpan.FromHours(24));
				ServicesProvider.Cache.Set("ReservationCode", reservationCode, TimeSpan.FromHours(24));
				ServicesProvider.Cache.Set("ECheckInSignature", Convert.ToBase64String(eCheckInSignature), TimeSpan.FromHours(24));
				ServicesProvider.Cache.Set("ECheckInIdentificationDocument", Convert.ToBase64String(eCheckInIdentificationDocument), TimeSpan.FromHours(24));
				ServicesProvider.Cache.Set("InstallationId", installationId, TimeSpan.FromHours(24));
				  
				var constraints = new AndroidX.Work.Constraints.Builder().SetRequiredNetworkType(NetworkType.Connected).Build();

				OneTimeWorkRequest workRequest = OneTimeWorkRequest.Builder.From<SubmitECheckInDocumentsIntentServiceWorker>()
					.SetConstraints(constraints)				 
					.Build();

				WorkManager.GetInstance(this.ApplicationContext).Enqueue(workRequest);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}

			//Intent uploadECheckInDocumentsIntent = new Intent(this, typeof(SubmitECheckInDocumentsIntentService));
			//StartService(uploadECheckInDocumentsIntent);
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("EcheckInDocumentsUploading", this.SubmitButton.Enabled ? Boolean.FalseString : Boolean.TrueString);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			this.SubmitButtonRegulator?.Dispose();
			this.SubmitButtonRegulator = null;

			this.SubmitButton.Click -= SubmitButton_Click;

			this.MessageSnackBar?.Dismiss();
			this.MessageSnackBar = null;

			this.ECheckInSubmitDialog?.Dismiss();
			this.ECheckInSubmitDialog = null;
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public void HandleECheckInSubmitDialogSelection()
		{
			Finish();
		}

		private class ECheckInSubmitDialogListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<ECheckInSubmitActivity> weakActivity;

			public ECheckInSubmitDialogListener(ECheckInSubmitActivity activity)
			{
				this.weakActivity = new WeakReference<ECheckInSubmitActivity>(activity);
			}

			public void OnClick(View v)
			{
				this.weakActivity.TryGetTarget(out ECheckInSubmitActivity activity);
				activity?.HandleECheckInSubmitDialogSelection();
			}
		}
	}
}