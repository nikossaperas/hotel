using System;
using Android.OS;
using Android.Views;
using Android.App;
using Android.Content.PM;
using Android.Widget;
using Hotel.Integrated.Droid.Services;
using Microsoft.AppCenter.Crashes;
using System.Threading.Tasks;
using Hotel.Integrated.Droid.Helpers;
using Xamarin.Essentials;
using Framework.Helpers;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.AppCompat.Widget;
using Android.Graphics;
using Android.Text.Method;
using Google.Android.Material.Snackbar;
using Hotel.Integrated.Droid.CustomViews;
using AndroidX.Work;
using Hotel.Integrated.Droid.Workers;
using Newtonsoft.Json;
using System.IO;
using Resource = Hotel.Integrated.Droid.Resource;


namespace Hotel.Integrated.Droid.Activities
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
		private ProgressBar SubmitProgressBar;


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
			this.SubmitProgressBar = this.FindViewById<ProgressBar>(Resource.Id.activity_echeckIn_submit_submit_progress);

			if (this.ParentView == null || this.SubmitButton == null ||
				this.TermsOfServiceTextView == null || this.IdentificationDocumentImageView == null ||
				this.SignatureImageView == null || this.SubmitProgressBar == null)
				return;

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

		private void SubmitButton_Click(object sender, EventArgs e)
		{
			try
			{
				if (this.SubmitButtonRegulator.GetAndSet(nameof(SubmitButton_Click)))
					return;

				//Show the loader
				this.SubmitProgressBar.Visibility = ViewStates.Visible;

				 _ = Task.Run(async () =>
				 {
					 string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");

					 string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();

					 string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();

					 string installationId = HotelApplication.Instance.InstallationId;

					 byte[] termsOfServicePhotoByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[];
					 string termsOfServicePhotoEncodedString = Convert.ToBase64String(termsOfServicePhotoByteArray);

					 byte[] identificationDocumentByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInIdentificationDocument") as byte[];
					 string identificationDocumentPhotoEncodedString = Convert.ToBase64String(identificationDocumentByteArray);

					 ECheckInSubmitModel eCheckinModel = new ECheckInSubmitModel { ServerAPIToken = serverAPIToken, FirebaseUserToken = firebaseUserToken , ReservationCode = reservationCode, InstallationId = installationId, IdentificationDocumentPhotoEncodedString = identificationDocumentPhotoEncodedString, TermsOfServicePhotoEncodedString = termsOfServicePhotoEncodedString };

					 StartUploadingProcess(JsonConvert.SerializeObject(eCheckinModel));

					 ServicesProvider.ECheckInService.CompleteECheckInUplaod();

					 ServicesProvider.StaticDataHolder.RemoveStaticObject("ECheckInSignature");
					 ServicesProvider.StaticDataHolder.RemoveStaticObject("ECheckInIdentificationDocument");
				 });

				MainThread.BeginInvokeOnMainThread(() =>
				{
					//Hide the loader
					this.SubmitProgressBar.Visibility = ViewStates.Gone;

					this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, "Your documents are uploading.You will be notified when completed.", Snackbar.LengthIndefinite);
					this.MessageSnackBar.SetAction(GetString(Resource.String.OK), new ECheckInSubmitDialogListener(this));
					this.MessageSnackBar.SetActionTextColor(Color.White);
					this.MessageSnackBar.Show();
				
				});
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		private void StartUploadingProcess(string body)
		{
			try
			{
				string localpath = System.IO.Path.Combine(FileSystem.CacheDirectory, "tempfile.txt");
				File.WriteAllText(localpath,body);

				AndroidX.Work.Constraints constraints = new AndroidX.Work.Constraints.Builder().SetRequiredNetworkType(NetworkType.Connected).Build();

				//https://stackoverflow.com/questions/67749284/how-does-setexpedited-work-and-is-it-as-goodreliable-as-a-foreground-service
				//TODO: You can request a WorkRequest to be run ASAP by using setExpedited when building it.
				//https://stackoverflow.com/questions/55349488/work-manager-not-working-when-app-is-killed-by-the-user-why
				//Work manager completely depends upon the manufacturer
				OneTimeWorkRequest workRequest = OneTimeWorkRequest.Builder.From<SubmitECheckInDocumentsIntentServiceWorker>()
					.SetConstraints(constraints)
					.Build();

				WorkManager.GetInstance(this.ApplicationContext).Enqueue(workRequest);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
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