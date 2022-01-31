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
using System.Collections.Generic;
using Android.Content;
using Android.Views.InputMethods;
using Hotel.Droid.Interfaces;
using Hotel.Droid.Listeners;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MealRequestsMonitorActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class AddMealMenuCategoryActivity : AbstractActivity, IStartDragListenerActivity
	{
		private RecyclerView CategoriesRecycler;
		private EditText NewCategoryEditText;
		private Button AddNewCategoryButton;
		private Button SaveCategoriesButton;
		private ProgressBar SaveCategoriesProrgessBar;
		private ItemTouchHelperCallBack TouchHelperCallBack;
		private ItemTouchHelper CategoryItemsTouchHelper;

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
			if (currentAddapter == null)
			{
				string mealMenu = ServicesProvider.Cache.Get("MealRequestMonitor_MealMenu");
				if (string.IsNullOrEmpty(mealMenu))
					Finish();

				MealMenu menu = JsonConvert.DeserializeObject<MealMenu>(mealMenu);

				var adapter = new AddMenuCategoryAdapter(menu.GetCategories().Select(c => new MenuCategoryModel { Id = c.Id, Name = c.Title, Order = c.Order }).ToList(), new MenuCategoryStartDragListener(this));
				this.CategoriesRecycler.SetAdapter(adapter);
				this.CategoriesRecycler.GetAdapter().NotifyDataSetChanged();

				this.TouchHelperCallBack = new ItemTouchHelperCallBack(adapter);
				this.CategoryItemsTouchHelper = new ItemTouchHelper(this.TouchHelperCallBack);
				this.CategoryItemsTouchHelper.AttachToRecyclerView(this.CategoriesRecycler);				
			}
		}

		public void StartDrag(RecyclerView.ViewHolder viewHolder)
		{
			this.CategoryItemsTouchHelper?.StartDrag(viewHolder);
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private void BindSubscriptions()
		{
			this.AddNewCategoryButton.Click += AddNewCategoryButton_Click;
		}

		private void AddNewCategoryButton_Click(object sender, System.EventArgs e)
		{
			if (string.IsNullOrEmpty(this.NewCategoryEditText.Text))
				return;

			if (this.CategoriesRecycler.GetAdapter() is AddMenuCategoryAdapter addMenuCategoryAdapter)
			{

				List<MenuCategoryModel> categories = addMenuCategoryAdapter.GetModel();
				categories.Add(new MenuCategoryModel { Name = this.NewCategoryEditText.Text, Order = categories.Count });

				addMenuCategoryAdapter.SetModel(categories);
				this.CategoriesRecycler.GetAdapter().NotifyDataSetChanged();

				//Clear the Edit Text
				this.NewCategoryEditText.Text = string.Empty;

				//Hide the keyboard
				InputMethodManager imm = (InputMethodManager)(this).GetSystemService(Context.InputMethodService);
				imm?.HideSoftInputFromWindow(this.ParentView.WindowToken, HideSoftInputFlags.None);
			}
		}

		private void DisposeSubscriptions()
		{
			this.AddNewCategoryButton.Click -= AddNewCategoryButton_Click;

			this.TouchHelperCallBack?.DisposeSubscriptions();
			this.CategoryItemsTouchHelper?.AttachToRecyclerView(null);
			this.CategoryItemsTouchHelper = null;
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnDestroy()
		{
			this.TouchHelperCallBack?.DisposeSubscriptions();
			this.CategoryItemsTouchHelper?.AttachToRecyclerView(null);
			this.CategoryItemsTouchHelper = null;

			(this.CategoriesRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
			this.CategoriesRecycler?.GetAdapter()?.Dispose();
			this.CategoriesRecycler.SetAdapter(null);

			base.OnDestroy();
		}		
	}
}