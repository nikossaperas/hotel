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
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using Framework.Models;
using AndroidX.ConstraintLayout.Widget;
using AndroidX.AppCompat.Widget;
using Android.Graphics;
using Android.Text.Method;
using Google.Android.Material.Snackbar;
using Hotel.Droid.CustomViews;
using Android.Content;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ECheckInSubmitActivity : AbstractActivity
	{
		private Button SubmitButton;
		private TextView TermsOfServiceTextView;
		private AppCompatImageView IdentificationDocumentImageView;
		private AppCompatImageView SignatureImageView;
		private ProgressBar SubmitProgressBar;
		private Snackbar MessageSnackBar { get; set; }
		private CustomAlertDialog ECheckInSubmitDialog;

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
			bool isECheckInComplted = ServicesProvider.ECheckInService.IsECheckinServiceCompleted();
			if (isECheckInComplted)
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
			this.SubmitButton.Click += SubmitButton_Click;
		}

		private void SubmitButton_Click(object sender, EventArgs e)
		{
			try
			{
				this.SubmitProgressBar.Visibility = ViewStates.Visible;

				_ = Task.Run(async () =>
				{
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string firebaseUserToken = await ServicesProvider.FirebaseClient.GetIdToken();
						httpClient.DefaultRequestHeaders.Add("FirebaseUserToken", firebaseUserToken);

						string reservationCode = (await SecureStorage.GetAsync("ReservationCode")).ToString();

						byte[] termsOfServicePhotoByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInSignature") as byte[];
						string termsOfServicePhotoEncodedString = Convert.ToBase64String(termsOfServicePhotoByteArray);

						byte[] identificationDocumentByteArray = ServicesProvider.StaticDataHolder.GetStaticObject("ECheckInIdentificationDocument") as byte[];
						string identificationDocumentPhotoEncodedString = Convert.ToBase64String(identificationDocumentByteArray);

						ECheckInModel eCheckinModel = new ECheckInModel { ReservationCode = reservationCode, IdentificationDocumentPhotoEncodedString = identificationDocumentPhotoEncodedString, TermsOfServicePhotoEncodedString = termsOfServicePhotoEncodedString };

						string jsonContent = JsonConvert.SerializeObject(eCheckinModel);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage eCheckInPostRequestResultsResponse = await httpClient.PostAsync(Urls.GetPostECheckInDataUrl(), content);

						if (eCheckInPostRequestResultsResponse.IsSuccessStatusCode)
							ServicesProvider.ECheckInService.CompleteECheckIn();

						if (UIHelper.IsActivityVisible(this))
						{
							MainThread.BeginInvokeOnMainThread(() =>
							{
								this.SubmitProgressBar.Visibility = ViewStates.Gone;

								if (eCheckInPostRequestResultsResponse.IsSuccessStatusCode)
								{
									//Disable the submit button - show succes alert
									this.ECheckInSubmitDialog = new CustomAlertDialog(this, "Your documents have beed submited!", cancelAnimation: false);
									this.ECheckInSubmitDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new ECheckInSubmitDialogListener(this));
									this.ECheckInSubmitDialog.SetCancelable(false);
									this.ECheckInSubmitDialog.Show();
								}
								else
								{
									this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthShort);
									this.MessageSnackBar.Show();
								}
							});
						}
					}
				});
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

		public void HandleECheckInSubmitDialogSelection()
		{
			ServicesProvider.StaticDataHolder.RemoveStaticObject("ECheckInSignature");
			ServicesProvider.StaticDataHolder.RemoveStaticObject("ECheckInIdentificationDocument");
			Finish();
		}

		private class ECheckInSubmitDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<ECheckInSubmitActivity> weakActivity;

			public ECheckInSubmitDialogListener(ECheckInSubmitActivity activity)
			{
				this.weakActivity = new WeakReference<ECheckInSubmitActivity>(activity);
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakActivity.TryGetTarget(out ECheckInSubmitActivity activity);
				activity?.HandleECheckInSubmitDialogSelection();
			}
		}
	}
}