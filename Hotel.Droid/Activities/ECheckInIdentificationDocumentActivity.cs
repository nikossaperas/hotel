using Android.OS;
using Android.Views;
using Android.App;
using Android.Content.PM;
using Android.Widget;
using Hotel.Droid.Helpers;
using Framework.Common;
using Xamarin.Essentials;
using System.Threading.Tasks;
using Android.Graphics;
using Exception = System.Exception;
using Stream = System.IO.Stream;
using Microsoft.AppCenter.Crashes;
using System.IO;
using AndroidX.AppCompat.Widget;
using System;
using Hotel.Droid.Services;
using AndroidX.ConstraintLayout.Widget;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ECheckInIdentificationDocumentActivity : AbstractActivity
	{
		private Button captureButton;
		private AppCompatImageView identityPhotoImageView;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_echeckin_identification_document);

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
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = "Identification Document";

			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_echeckIn_identification_document_constraint_layout);
			this.captureButton = this.FindViewById<Button>(Resource.Id.activity_echeckIn_identification_document_btn_capture);
			this.identityPhotoImageView = this.FindViewById<AppCompatImageView>(Resource.Id.activity_echeckIn_identification_document_photo);

			if (this.ParentView == null || this.captureButton == null || this.identityPhotoImageView == null)
				return;

			BindSubscriptions();
		}

		private void BindSubscriptions()
		{
			this.captureButton.Click += CaptureButton_Click;
		}

		private async void CaptureButton_Click(object sender, System.EventArgs e)
		{
			if (!MediaPicker.IsCaptureSupported)
			{
				//Show alert //Message: Photo Capture not supported
				return;
			}

			PermissionStatus cameraStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
			if (cameraStatus != PermissionStatus.Granted)
			{
				cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();
			}

			if (cameraStatus != PermissionStatus.Granted)
				return;

			//Is this required? - think yes!
			//PermissionStatus storageStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();

			//if (storageStatus != PermissionStatus.Granted)
			//{
			//	storageStatus = await Permissions.RequestAsync<Permissions.StorageWrite>();
			//}

			//if (storageStatus != PermissionStatus.Granted)
			//	return;

			FileResult fileResult = await MediaPicker.CapturePhotoAsync(new MediaPickerOptions { Title = "Take a photo of your Identification Document" });

			await SetIdentityImage(fileResult);
		}

		private async Task SetIdentityImage(FileResult fileResult)
		{
			try
			{
				if (fileResult != null)
				{
					Bitmap bitmap = null;
					await Task.Run(async () =>
					{
						Stream stream = await fileResult.OpenReadAsync();
						byte[] byteArrayImage = null;
						using (MemoryStream ms = new MemoryStream())
						{
							await stream.CopyToAsync(ms);
							byteArrayImage = ms.ToArray();
						}

						ServicesProvider.StaticDataHolder.AddStaticObject("ECheckInIdentificationDocument", byteArrayImage);

						bitmap = await BitmapFactory.DecodeByteArrayAsync(byteArrayImage, 0, byteArrayImage.Length);
					});

					if (bitmap != null)
					{
						MainThread.BeginInvokeOnMainThread(() =>
						{
							this.identityPhotoImageView.SetImageBitmap(bitmap);
						});
					}
				}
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
			this.captureButton.Click -= CaptureButton_Click;
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnDestroy()
		{
			ServicesProvider.StaticDataHolder.RemoveStaticObject("ECheckInIdentificationDocument");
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