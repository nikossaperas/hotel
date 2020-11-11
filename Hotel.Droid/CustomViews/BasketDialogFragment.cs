using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Hotel.Droid.Adapters;
using System.Linq;
using Hotel.Droid.Factories;

namespace Hotel.Droid.CustomViews
{
	public class BasketDialogFragment : Android.Support.V4.App.DialogFragment
	{
		private MealRequest mealRequest;

		private RecyclerView orderItemsRecycler;
		private TextView orderTotalTextView;
		private RadioButton HaveOnRoomRadioButton;
		private RadioButton HaveOnRestaurantRadioButton;
		private TextView MealRequestNotes;


		public BasketDialogFragment(MealRequest model)
		{
			this.mealRequest = model;
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			View view = inflater.Inflate(Resource.Layout.alert_dialog_basket, container, false);
			
			return view;
		}

		private void Init()
		{
			this.orderItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.alert_dialog_basket_recyclerView);
			this.orderItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Context, LinearLayoutManager.Vertical, false));
			this.orderItemsRecycler.NestedScrollingEnabled = false;
			this.orderItemsRecycler.SetAdapter(new MealRequestBasketAdapter(this.mealRequest.BasketItems.Values.Select(item => { return MealRequestModelsFactory.MealRequestBasketItemToMealMenuItemFlatModel(item);}).ToList(),viewMode:true));
			this.orderItemsRecycler.GetAdapter().NotifyDataSetChanged();

			this.orderTotalTextView = this.View.FindViewById<TextView>(Resource.Id.alert_dialog_basket_total_textview);
			this.orderTotalTextView.Text = $"Total  {this.mealRequest.Total} €";

			this.MealRequestNotes = this.View.FindViewById<TextView>(Resource.Id.alert_dialog_basket_notes_text_view);
			this.MealRequestNotes.Text = this.mealRequest.Notes;

			this.HaveOnRoomRadioButton = this.View.FindViewById<RadioButton>(Resource.Id.alert_dialog_basket_room_checkbox);
			this.HaveOnRoomRadioButton.Checked = this.mealRequest.HaveOnRoom;
			this.HaveOnRoomRadioButton.Enabled = false;

			this.HaveOnRestaurantRadioButton = this.View.FindViewById<RadioButton>(Resource.Id.alert_dialog_basket_restaurant_checkbox);
			this.HaveOnRestaurantRadioButton.Checked = this.mealRequest.HaveOnRestaurant;
			this.HaveOnRestaurantRadioButton.Enabled = false;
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