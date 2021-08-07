using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Adapters;
using System.Linq;
using AndroidX.Fragment.App;
using Hotel.Droid.Factories;

namespace Hotel.Droid.CustomViews
{

	public class WineRequestDetailsDialogFragment : DialogFragment
	{
		private WineRequest WineRequest;
		private RecyclerView orderItemsRecycler;
		private TextView WineRequestNotes;

		public WineRequestDetailsDialogFragment(WineRequest model)
		{
			this.WineRequest = model;
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			View view = inflater.Inflate(Resource.Layout.alert_dialog_wine_request_basket, container, false);

			return view;
		}

		private void Init()
		{
			this.orderItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.alert_dialog_wine_request_basket_recyclerView);
			this.WineRequestNotes = this.View.FindViewById<TextView>(Resource.Id.alert_dialog_wine_request_basket_notes_text_view);

			if (this.orderItemsRecycler == null || this.WineRequestNotes == null)
				return;

			this.orderItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Context, LinearLayoutManager.Vertical, false));
			this.orderItemsRecycler.NestedScrollingEnabled = false;
			this.orderItemsRecycler.SetAdapter(new WineRequestBasketAdapter(this.WineRequest.BasketItems.Values.Select(item => { return WineRequestModelsFactory.WineRequestBasketItemToBarBasketProduct(item); }).ToList(), viewMode: true));
			this.orderItemsRecycler.GetAdapter().NotifyDataSetChanged();

			this.WineRequestNotes.Text = string.Empty;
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