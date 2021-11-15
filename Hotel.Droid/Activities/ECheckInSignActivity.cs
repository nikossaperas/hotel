using System;
using Android.OS;
using Android.Views;
using Android.App;
using Android.Content.PM;
using Android.Widget; 
using Hotel.Droid.CustomViews;
using System.IO;
using Hotel.Droid.Services;
using Microsoft.AppCenter.Crashes;
using AndroidX.CardView.Widget;
using AndroidX.Core.Content;
using Android.Graphics;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class ECheckInSignActivity : AbstractActivity
	{
		private SignaturePadView ECheckInSignaturePadView;
		private Button SignatureOKButton;
		private CardView SignatureCardView;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_echeckin_sign);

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
				titleBarTextView.Text = "Terms of Service";

			this.ECheckInSignaturePadView = this.FindViewById<SignaturePadView>(Resource.Id.activity_echckin_SignaturepadView);
			this.SignatureOKButton = this.FindViewById<Button>(Resource.Id.activity_echeckin_sign_ok_button);
			this.SignatureCardView = this.FindViewById<CardView>(Resource.Id.activity_echeckin_signature_cardview);

			if (this.ECheckInSignaturePadView == null || this.SignatureOKButton == null || this.SignatureCardView == null)
				return;

			this.ECheckInSignaturePadView.SignatureLineColor = Android.Graphics.Color.Black;
			this.ECheckInSignaturePadView.CaptionTextColor = new Color(ContextCompat.GetColor(this, Resource.Color.colorPrimaryDark));

			this.SignatureCardView?.SetBackgroundResource(Resource.Drawable.card_view_border);

			BindSubscriptions();
		}

		private void BindSubscriptions()
		{
			this.SignatureOKButton.Click += SignOKButton_Click;
			this.ECheckInSignaturePadView.StrokeCompleted += ECheckInSignaturePadView_StrokeCompleted;
			this.ECheckInSignaturePadView.Cleared += ECheckInSignaturePadView_Cleared;
		}

		private void ECheckInSignaturePadView_Cleared(object sender, EventArgs e)
		{
			UpdateControls();
		}

		private void ECheckInSignaturePadView_StrokeCompleted(object sender, EventArgs e)
		{
			UpdateControls();
		}

		private void UpdateControls()
		{
			this.SignatureOKButton.Enabled = !this.ECheckInSignaturePadView.IsBlank;
		}

		private async void SignOKButton_Click(object sender, EventArgs e)
		{
			try
			{
				//https://stackoverflow.com/questions/17112314/converting-uiimage-to-byte-array
				//Using JPeg to keep the orientation
				Stream signatureImageStream = await this.ECheckInSignaturePadView.GetImageStreamAsync(SignatureImageFormat.Jpeg, new ImageConstructionSettings { StrokeWidth = 2f, StrokeColor = Android.Graphics.Color.Black, BackgroundColor = Android.Graphics.Color.White });

				byte[] byteArrayImage = null;
				using (MemoryStream ms = new MemoryStream())
				{
					await signatureImageStream.CopyToAsync(ms);
					byteArrayImage = ms.ToArray();
				}

				ServicesProvider.StaticDataHolder.AddStaticObject("ECheckInSignature", byteArrayImage);

				this.ECheckInSignaturePadView.Clear();

				Finish();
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
			this.SignatureOKButton.Click -= SignOKButton_Click;
			this.ECheckInSignaturePadView.StrokeCompleted -= ECheckInSignaturePadView_StrokeCompleted;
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
	}
}