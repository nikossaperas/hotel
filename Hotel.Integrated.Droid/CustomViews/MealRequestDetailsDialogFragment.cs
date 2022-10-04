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
	public class MealRequestDetailsDialogFragment : DialogFragment
	{
		private MealRequest mealRequest;
		private RecyclerView orderItemsRecycler;
		private TextView orderTotalTextView;
		private RadioButton haveOnRoomRadioButton;
		private RadioButton haveOnRestaurantRadioButton;
		private TextView mealRequestNotes;

		public MealRequestDetailsDialogFragment(MealRequest model)
		{
			this.mealRequest = model;
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			View view = inflater.Inflate(Resource.Layout.alert_dialog_meal_request_basket, container, false);

			return view;
		}

		private void Init()
		{
			this.orderItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.alert_dialog_meal_request_basket_recyclerView);
			this.orderTotalTextView = this.View.FindViewById<TextView>(Resource.Id.alert_dialog_meal_request_basket_total_textview);
			this.mealRequestNotes = this.View.FindViewById<TextView>(Resource.Id.alert_dialog_meal_request_basket_notes_text_view);
			this.haveOnRoomRadioButton = this.View.FindViewById<RadioButton>(Resource.Id.alert_dialog_meal_request_basket_room_checkbox);
			this.haveOnRestaurantRadioButton = this.View.FindViewById<RadioButton>(Resource.Id.alert_dialog_meal_request_basket_restaurant_checkbox);

			if (this.orderItemsRecycler == null || this.orderTotalTextView == null ||
				this.mealRequestNotes == null || this.haveOnRoomRadioButton == null ||
				this.haveOnRestaurantRadioButton == null)
				return;

			this.orderItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Context, LinearLayoutManager.Vertical, false));
			this.orderItemsRecycler.NestedScrollingEnabled = false;
			this.orderItemsRecycler.SetAdapter(new MealRequestBasketAdapter(this.mealRequest.BasketItems.Values.Select(item => { return MealRequestModelsFactory.MealRequestBasketItemToMealMenuItemFlatModel(item); }).ToList(), viewMode: true));
			this.orderItemsRecycler.GetAdapter().NotifyDataSetChanged();

			this.orderTotalTextView.Text = $"Total  {this.mealRequest.Total} €";

			this.mealRequestNotes.Text = this.mealRequest.Notes;

			this.haveOnRoomRadioButton.Checked = this.mealRequest.HaveOnRoom;
			this.haveOnRoomRadioButton.Enabled = false;

			this.haveOnRestaurantRadioButton.Checked = this.mealRequest.HaveOnRestaurant;
			this.haveOnRestaurantRadioButton.Enabled = false;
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