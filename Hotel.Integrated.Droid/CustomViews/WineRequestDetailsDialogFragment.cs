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

	public class WineRequestDetailsDialogFragment : DialogFragment
	{
		private WineRequest WineRequest;
		private RecyclerView orderItemsRecycler;		 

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
			 

			if (this.orderItemsRecycler == null)
				return;

			this.orderItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Context, LinearLayoutManager.Vertical, false));
			this.orderItemsRecycler.NestedScrollingEnabled = false;
			this.orderItemsRecycler.SetAdapter(new WineRequestBasketAdapter(this.WineRequest.BasketItems.Values.Select(item => { return WineRequestModelsFactory.WineRequestBasketItemToBarBasketProduct(item); }).ToList(), viewMode: true));
			this.orderItemsRecycler.GetAdapter().NotifyDataSetChanged(); 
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