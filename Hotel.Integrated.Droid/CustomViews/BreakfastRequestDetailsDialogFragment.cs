using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Integrated.Droid.Adapters;
using System.Linq;
using AndroidX.Fragment.App;
using Hotel.Integrated.Droid.Factories;
using Resource = Hotel.Integrated.Droid.Resource;
using DialogFragment = AndroidX.Fragment.App.DialogFragment;

namespace Hotel.Integrated.Droid.CustomViews
{

	public class BreakfastRequestDetailsDialogFragment : DialogFragment
	{
		private BreakfastRequest BreakfastRequest;
		private RecyclerView orderItemsRecycler;
		private TextView BreakfastRequestNotes;

		public BreakfastRequestDetailsDialogFragment(BreakfastRequest model)
		{
			this.BreakfastRequest = model;
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			View view = inflater.Inflate(Resource.Layout.alert_dialog_breakfast_request_basket, container, false);

			return view;
		}

		private void Init()
		{
			this.orderItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.alert_dialog_breakfast_request_basket_recyclerView);
			this.BreakfastRequestNotes = this.View.FindViewById<TextView>(Resource.Id.alert_dialog_breakfast_request_basket_notes_text_view);

			if (this.orderItemsRecycler == null || this.BreakfastRequestNotes == null)
				return;

			this.orderItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Context, LinearLayoutManager.Vertical, false));
			this.orderItemsRecycler.NestedScrollingEnabled = false;
			this.orderItemsRecycler.SetAdapter(new BreakfastRequestBasketAdapter(this.BreakfastRequest.BasketItems.Values.Select(item => { return BreakfastRequestModelFactory.BreakfastRequestBasketItemToBreakfastItemFlatModel(item); }).ToList(), viewMode: true));
			this.orderItemsRecycler.GetAdapter().NotifyDataSetChanged();

			this.BreakfastRequestNotes.Text = this.BreakfastRequest.Notes;
		}

		public void DisposeSubscriptions()
		{
			this.orderItemsRecycler?.SetLayoutManager(null);
			this.orderItemsRecycler?.SetAdapter(null);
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