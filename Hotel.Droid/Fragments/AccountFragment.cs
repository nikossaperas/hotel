using Android.OS;
using Android.Views;

namespace Hotel.Droid.Fragments
{
	public class AccountFragment : AbstractFragment
	{
		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_account, container, false);
		}

		public override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			this.Activity.SupportFragmentManager.BeginTransaction().Replace(Resource.Id.fragment_account_container, new VerifyReservationFragment()).Commit();
		}

		public void Init()
		{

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