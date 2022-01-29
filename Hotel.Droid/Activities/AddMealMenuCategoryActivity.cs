using System.Linq;
using System.Reactive.Linq;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Framework.Models;
using Newtonsoft.Json;
using AndroidX.RecyclerView.Widget;
using Hotel.Droid.Services;
using Hotel.Droid.Adapters;
using AndroidX.ConstraintLayout.Widget;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MealRequestsMonitorActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class AddMealMenuCategoryActivity : AbstractActivity
	{
		private RecyclerView CategoriesRecycler;
		private EditText NewCategoryEditText;
		private Button AddNewCategoryButton;
		private Button SaveCategoriesButton;
		private ProgressBar SaveCategoriesProrgessBar;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_add_meal_menu_category);

			if (this.SupportActionBar == null)
				return;

			this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
			this.SupportActionBar.SetDisplayShowHomeEnabled(true);

			this.SupportActionBar.SetDisplayShowCustomEnabled(true);
			this.SupportActionBar.SetDisplayShowTitleEnabled(false);

			View titleBarView = LayoutInflater.From(this)?.Inflate(Resource.Layout.activity_title_bar, null);

			if (titleBarView != null)
				this.SupportActionBar.CustomView = titleBarView;
		}

		private void Init()
		{
			this.ParentView = FindViewById<ConstraintLayout>(Resource.Id.activity_add_meal_menu_category_constraintLayout);
			this.CategoriesRecycler = FindViewById<RecyclerView>(Resource.Id.activity_add_meal_menu_category_recyclerView);
			this.NewCategoryEditText = FindViewById<EditText>(Resource.Id.edit_text_echeckin_monitor_room_number);
			this.AddNewCategoryButton = FindViewById<Button>(Resource.Id.activity_add_meal_menu_category_add_button);
			this.SaveCategoriesButton = FindViewById<Button>(Resource.Id.activity_add_meal_menu_category_save_button);
			this.SaveCategoriesProrgessBar = FindViewById<ProgressBar>(Resource.Id.activity_add_meal_menu_category_save_progressbar);

			if (this.ParentView == null || this.CategoriesRecycler == null ||
				this.NewCategoryEditText == null || this.AddNewCategoryButton == null ||
				this.SaveCategoriesButton == null || this.SaveCategoriesProrgessBar == null)
				return;

			if (this.CategoriesRecycler.GetLayoutManager() == null)
				this.CategoriesRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			this.CategoriesRecycler.SaveEnabled = true;
			this.CategoriesRecycler.NestedScrollingEnabled = false;
			

			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{
			var currentAddapter = this.CategoriesRecycler.GetAdapter();
			if(currentAddapter == null)
			{
				string mealMenu = ServicesProvider.Cache.Get("MealRequestMonitor_MealMenu");
				if (string.IsNullOrEmpty(mealMenu))
					Finish();

				MealMenu menu = JsonConvert.DeserializeObject<MealMenu>(mealMenu);

				this.CategoriesRecycler.SetAdapter(new AddMenuCategoryAdapter(menu.GetCategories().Select(c => new MenuCategoryModel { Id = c.Id, Name = c.Title, Order = c.Order }).ToList()));
				this.CategoriesRecycler.GetAdapter().NotifyDataSetChanged();
			}			
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private void BindSubscriptions()
		{

		}

		private void DisposeSubscriptions()
		{

		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}
	}
}