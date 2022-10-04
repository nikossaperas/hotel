using System;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.ConstraintLayout.Widget;
using Framework.Helpers;
using Hotel.Integrated.Droid.Activities;
using Hotel.Integrated.Droid.Helpers;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Fragments
{
	public class InfoFragment : AbstractFragment
	{
		private ConstraintLayout restaurantsConstraint;
		private ConstraintLayout museumsConstraint;
		private ConstraintLayout souvenirsConstraint;
		private ConstraintLayout transportationConstraint;
		private TextView infoExplanatoryText;
		private ClickRegulator clickRegulator;

		enum InfoOptions
		{
			Restaurants,
			Museums,
			Souvenirs,
			Transportation
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_info, container, false);
		}

		public void Init()
		{

			this.infoExplanatoryText = this.View.FindViewById<TextView>(Resource.Id.fragment_info_explanatory_textview);
			this.restaurantsConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_info_restaurants_constraint);
			this.museumsConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_info_museums_constraint);
			this.souvenirsConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_info_souvenirsandlocalproducts_constraint);
			this.transportationConstraint = this.View.FindViewById<ConstraintLayout>(Resource.Id.fragment_info_transportation_constraint);

			if (infoExplanatoryText == null || restaurantsConstraint == null ||
				museumsConstraint == null || souvenirsConstraint == null ||
				transportationConstraint == null)
				return;

			infoExplanatoryText.TextFormatted = DroidUtils.FromHtml(GetString(Resource.String.Information));

			BindSubscriptions();
		}

		private void RestaurantsConstraint_Click(object sender, EventArgs e)
		{
			if(this.clickRegulator.GetAndSet(nameof(InfoFragment),preventOtherClicks:true))
				return;

			GotToInfoActivity(InfoOptions.Restaurants);
		}

		private void MuseumsConstraint_Click(object sender, EventArgs e)
		{
			if(this.clickRegulator.GetAndSet(nameof(InfoFragment),preventOtherClicks:true))
				return;

			GotToInfoActivity(InfoOptions.Museums);
		}

		private void SouvenirsConstraint_Click(object sender, EventArgs e)
		{
			if(this.clickRegulator.GetAndSet(nameof(InfoFragment),preventOtherClicks:true))
				return;

			GotToInfoActivity(InfoOptions.Souvenirs);
		}

		private void TransportationConstraint_Click(object sender, EventArgs e)
		{
			if(this.clickRegulator.GetAndSet(nameof(InfoFragment),preventOtherClicks:true))
				return;

			GotToInfoActivity(InfoOptions.Transportation);
		}

		private void GotToInfoActivity(InfoOptions selection)
		{
			Intent infoActivityIntent = new Intent(Application.Context, typeof(InfoTypeActivity));
			infoActivityIntent.PutExtra("InfoOption", selection.ToString());
			this.Activity.StartActivity(infoActivityIntent);
		}

		private void BindSubscriptions()
		{
			this.clickRegulator = new ClickRegulator();

			restaurantsConstraint.Click += RestaurantsConstraint_Click;
			museumsConstraint.Click += MuseumsConstraint_Click;
			souvenirsConstraint.Click += SouvenirsConstraint_Click;
			transportationConstraint.Click += TransportationConstraint_Click;
		}

		public void DisposeSubscriptions()
		{
			this.clickRegulator?.Dispose();
			this.clickRegulator = null;

			restaurantsConstraint.Click -= RestaurantsConstraint_Click;
			museumsConstraint.Click -= MuseumsConstraint_Click;
			souvenirsConstraint.Click -= SouvenirsConstraint_Click;
			transportationConstraint.Click -= TransportationConstraint_Click;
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