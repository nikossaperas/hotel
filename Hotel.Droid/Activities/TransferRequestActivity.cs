using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Hotel.Droid.Fragments;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class TransferRequestActivity : AbstractActivity
	{
		private TransferRequestFragment TransferRequestFragment { get; set; }

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_transfer_request);

			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);

				this.SupportActionBar.SetDisplayShowCustomEnabled(true);
				this.SupportActionBar.SetDisplayShowTitleEnabled(false);

				View titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
				titleBarView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = "Transfer Request";
				this.SupportActionBar.CustomView = titleBarView;
			}
		}

		public void ResetTransferRequestFragment()
		{
			this.TransferRequestFragment?.DisposeSubscriptions();
			this.TransferRequestFragment?.Init();
		}

		private void Init()
		{
			this.ParentView = this.FindViewById<View>(Resource.Id.activity_transfer_request_constraint_layout);
			this.TransferRequestFragment = this.SupportFragmentManager.FindFragmentById(Resource.Id.fragment_transfer_request) as TransferRequestFragment;
		}

		public void DisposeSubscriptions()
		{
			
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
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