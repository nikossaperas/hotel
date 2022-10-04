using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.Fragment.App;
using Framework.Models;
using Resource = Hotel.Integrated.Droid.Resource;
using DialogFragment = AndroidX.Fragment.App.DialogFragment;

namespace Hotel.Integrated.Droid.CustomViews
{
	public class BasicServiceDialogFragment : DialogFragment
	{
		private BasicServiceRequest basicServiceRequest;
		private TextView basicServiceActionDataTextView;


		public BasicServiceDialogFragment(BasicServiceRequest model)
		{
			this.basicServiceRequest = model;
		}
		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			View view = inflater.Inflate(Resource.Layout.alert_dialog_basic_service, container, false);

			return view;
		}

		private void Init()
		{
			if (this.Resources.DisplayMetrics == null)
				return;

			this.Dialog?.Window?.SetLayout((int)(this.Resources.DisplayMetrics.WidthPixels * 0.8), (int)(this.Resources.DisplayMetrics.HeightPixels * 0.5));

			this.basicServiceActionDataTextView = this.View.FindViewById<TextView>(Resource.Id.alert_dialog_basic_service_action_data_textview);
			if (this.basicServiceActionDataTextView != null)
				this.basicServiceActionDataTextView.Text = this.basicServiceRequest.ActionData;
		}

		public void DisposeSubscriptions()
		{

		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}
	}
}