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
using Framework.Helpers;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Helpers;
using System.Threading.Tasks;
using Xamarin.Essentials;
using System.Text;
using System.Net.Http;
using System;
using Microsoft.AppCenter.Crashes;
using Hotel.Droid.CustomViews;

namespace Hotel.Droid.Activities
{

	[Activity(ParentActivity = typeof(BreakfastRequestsMonitorActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class AddBreakfastMenuCategoryActivity : AbstractActivity, IStartDragListenerActivity
	{
		private RecyclerView CategoriesRecycler;
		private EditText NewCategoryEditText;
		private Button AddNewCategoryButton;
		private Button SaveCategoriesButton;
		private Button CancelButton;
		private ProgressBar SaveCategoriesProrgessBar;
		private ItemTouchHelperCallBack TouchHelperCallBack;
		private ItemTouchHelper CategoryItemsTouchHelper;
		private ClickRegulator BreakfastMenuCategoriesClickRegulator;
		private CustomAlertDialog BreakfastMenuCategoriesSaveDialog;
		private Snackbar MessageSnackBar { get; set; }

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_add_breakfast_menu_category);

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
			this.ParentView = FindViewById<ConstraintLayout>(Resource.Id.activity_add_breakfast_menu_category_constraintLayout);
			this.CategoriesRecycler = FindViewById<RecyclerView>(Resource.Id.activity_add_breakfast_menu_category_recyclerView);
			this.NewCategoryEditText = FindViewById<EditText>(Resource.Id.activity_add_breakfast_menu_category_name_edit_text);
			this.AddNewCategoryButton = FindViewById<Button>(Resource.Id.activity_add_breakfast_menu_category_add_button);
			this.SaveCategoriesButton = FindViewById<Button>(Resource.Id.activity_add_breakfast_menu_category_save_button);
			this.SaveCategoriesProrgessBar = FindViewById<ProgressBar>(Resource.Id.activity_add_breakfast_menu_category_save_progressbar);
			this.CancelButton = FindViewById<Button>(Resource.Id.activity_add_breakfast_menu_category_cancel_button);

			if (this.ParentView == null || this.CategoriesRecycler == null ||
				this.NewCategoryEditText == null || this.AddNewCategoryButton == null ||
				this.SaveCategoriesButton == null || this.SaveCategoriesProrgessBar == null || this.CancelButton == null)
				return;

			if (this.CategoriesRecycler.GetLayoutManager() == null)
				this.CategoriesRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			this.CategoriesRecycler.SaveEnabled = true;
			this.CategoriesRecycler.NestedScrollingEnabled = false;

			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = "Breakfast Menu Categories";

			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{
			var currentAddapter = this.CategoriesRecycler.GetAdapter();
			if (currentAddapter == null)
			{
				string breakfastMenu = ServicesProvider.Cache.Get("BreakfastRequestMonitor_BreakfastMenu");
				if (string.IsNullOrEmpty(breakfastMenu))
					Finish();

				BreakfastMenu menu = JsonConvert.DeserializeObject<BreakfastMenu>(breakfastMenu);

				var adapter = new AddMenuCategoryAdapter(menu.GetCategories().Select(c => new MenuCategoryModel { Id = c.Id, Name = c.Title, Order = c.Order }).ToList(), new MenuCategoryStartDragListener(this), new BreakfastMenuCategoryItemClickListener(this)); 
				this.CategoriesRecycler.SetAdapter(adapter);
				this.CategoriesRecycler.GetAdapter().NotifyDataSetChanged();				
			}

			this.TouchHelperCallBack = new ItemTouchHelperCallBack(this.CategoriesRecycler.GetAdapter() as IItemTouchHelperAdapter);
			this.CategoryItemsTouchHelper = new ItemTouchHelper(this.TouchHelperCallBack);
			this.CategoryItemsTouchHelper.AttachToRecyclerView(this.CategoriesRecycler);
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
			this.BreakfastMenuCategoriesClickRegulator = new ClickRegulator();

			this.AddNewCategoryButton.Click += AddNewCategoryButton_Click;
			this.SaveCategoriesButton.Click += SaveCategoriesButton_Click;
			this.CancelButton.Click += CancelButton_Click;

		}

		public void HandleAddCategoriesSave(string message)
		{
			this.BreakfastMenuCategoriesClickRegulator.Reset(nameof(AddBreakfastMenuCategoryActivity));
			this.SaveCategoriesProrgessBar.Visibility = ViewStates.Gone;

			if (!string.IsNullOrEmpty(message))
			{
				UIHelper.ShowSnackBar(this, message, Snackbar.LengthShort);
				return;
			}

			UIHelper.ShowSnackBar(this, "Categories Saved!", Snackbar.LengthShort);
		}

		private void SaveCategoriesButton_Click(object sender, System.EventArgs e)
		{
			if (this.BreakfastMenuCategoriesClickRegulator.GetAndSet(nameof(AddBreakfastMenuCategoryActivity)))
				return;

			this.SaveCategoriesProrgessBar.Visibility = ViewStates.Visible;

			List<MenuCategoryModel> updatedCategories = (this.CategoriesRecycler.GetAdapter() as AddMenuCategoryAdapter)?.GetModel();
			IEnumerable<BreakfastMenuCategoryModel> breakfastMenuCategoryModel = updatedCategories.Select(c => new BreakfastMenuCategoryModel { Id = c.Id, Name = c.Name, Order = c.Order });

			_ = Task.Run(async () =>
			{
				try
				{
					using (HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler()))
					{
						string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

						string partnerToken = await SecureStorage.GetAsync("PartnerToken");
						httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

						string jsonContent = JsonConvert.SerializeObject(breakfastMenuCategoryModel);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage postBreakfastMenuCategoriesRequestResponse = await httpClient.PostAsync(Urls.GetPostBreakfastMenuCategoriesUrl(), content);

						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (!UIHelper.IsActivityVisible(this))
								return;

							this.SaveCategoriesProrgessBar.Visibility = ViewStates.Gone;

							if (postBreakfastMenuCategoriesRequestResponse.IsSuccessStatusCode)
							{
								//show succes alert
								this.BreakfastMenuCategoriesSaveDialog = new CustomAlertDialog(this, "Breakfast menu has been updated", cancelAnimation: false);
								this.BreakfastMenuCategoriesSaveDialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), new BreakfastMenuCategoriesSaveDialogListener(this));
								this.BreakfastMenuCategoriesSaveDialog.SetCancelable(false);
								this.BreakfastMenuCategoriesSaveDialog.SetAnimationAndPlay("requested_service_accepted.json");

								this.BreakfastMenuCategoriesSaveDialog.Show();
							}
							else
							{
								this.MessageSnackBar = UIHelper.GetSnackBar(this.ParentView, this.GetString(Resource.String.general_error), Snackbar.LengthShort);
								this.MessageSnackBar.Show();
							}
						});
					}
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);
				}
			});
		}

		public void CategoriesSaveDialogSelection()
		{
			Finish();
		}

		private void CancelButton_Click(object sender, System.EventArgs e)
		{
			if (this.BreakfastMenuCategoriesClickRegulator.GetAndSet(nameof(AddBreakfastMenuCategoryActivity)))
				return;

			string BreakfastMenu = ServicesProvider.Cache.Get("BreakfastRequestMonitor_BreakfastMenu");
			if (string.IsNullOrEmpty(BreakfastMenu))
				Finish();

			if (!(this.CategoriesRecycler.GetAdapter() is AddMenuCategoryAdapter addMenuCategoryAdapter))
				return;

			BreakfastMenu menu = JsonConvert.DeserializeObject<BreakfastMenu>(BreakfastMenu);
			addMenuCategoryAdapter.SetModel(menu.GetCategories().Select(c => new MenuCategoryModel { Id = c.Id, Name = c.Title, Order = c.Order }).ToList());

			addMenuCategoryAdapter.NotifyDataSetChanged();

			this.BreakfastMenuCategoriesClickRegulator.Reset(nameof(AddBreakfastMenuCategoryActivity));
		}

		private void AddNewCategoryButton_Click(object sender, System.EventArgs e)
		{
			if (string.IsNullOrEmpty(this.NewCategoryEditText.Text))
				return;

			if (this.BreakfastMenuCategoriesClickRegulator.GetAndSet(nameof(AddBreakfastMenuCategoryActivity)))
				return;

			if (this.CategoriesRecycler.GetAdapter() is AddMenuCategoryAdapter addMenuCategoryAdapter)
			{
				List<MenuCategoryModel> categories = addMenuCategoryAdapter.GetModel();
				categories.Add(new MenuCategoryModel { Name = this.NewCategoryEditText.Text.Trim(), Order = categories.Count });

				addMenuCategoryAdapter.SetModel(categories);
				this.CategoriesRecycler.GetAdapter().NotifyDataSetChanged();

				//Clear the Edit Text
				this.NewCategoryEditText.Text = string.Empty;

				//Hide the keyboard
				InputMethodManager imm = (InputMethodManager)(this).GetSystemService(Context.InputMethodService);
				imm?.HideSoftInputFromWindow(this.ParentView.WindowToken, HideSoftInputFlags.None);
			}

			this.BreakfastMenuCategoriesClickRegulator.Reset(nameof(AddBreakfastMenuCategoryActivity));
		}

		private void DisposeSubscriptions()
		{
			this.BreakfastMenuCategoriesClickRegulator?.Dispose();
			this.BreakfastMenuCategoriesClickRegulator = null;

			this.AddNewCategoryButton.Click -= AddNewCategoryButton_Click;
			this.SaveCategoriesButton.Click -= SaveCategoriesButton_Click;
			this.CancelButton.Click -= CancelButton_Click;

			this.TouchHelperCallBack?.DisposeSubscriptions();
			this.CategoryItemsTouchHelper?.AttachToRecyclerView(null);
			this.CategoryItemsTouchHelper = null;

			this.MessageSnackBar?.Dismiss();
			this.MessageSnackBar = null;

			this.BreakfastMenuCategoriesSaveDialog?.Dismiss();
			this.BreakfastMenuCategoriesSaveDialog = null;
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

		public void HandleMenuCategoryTitleClicked(string categoryId)
		{
			List<MenuCategoryModel> menuCategoryModels = (this.CategoriesRecycler.GetAdapter() as AddMenuCategoryAdapter)?.GetModel();
			MenuCategoryModel menuCategoryModel = menuCategoryModels.FirstOrDefault(c => c.Id == categoryId);
			
			if (menuCategoryModel == null)
				return;

			Intent addBreakfastMenuCategoryPhotoActivity = new Intent(this, typeof(AddBreakfastMenuCategoryPhotoActivity));

			addBreakfastMenuCategoryPhotoActivity.PutExtra("menuCategoryModel", JsonConvert.SerializeObject(menuCategoryModel));
			this.StartActivity(addBreakfastMenuCategoryPhotoActivity);
		}

		private class BreakfastMenuCategoriesSaveDialogListener : Java.Lang.Object, IDialogInterfaceOnClickListener
		{
			private WeakReference<AddBreakfastMenuCategoryActivity> weakActivity;

			public BreakfastMenuCategoriesSaveDialogListener(AddBreakfastMenuCategoryActivity activity)
			{
				this.weakActivity = new WeakReference<AddBreakfastMenuCategoryActivity>(activity);
			}

			public void OnClick(IDialogInterface dialog, int which)
			{
				this.weakActivity.TryGetTarget(out AddBreakfastMenuCategoryActivity activity);
				activity?.CategoriesSaveDialogSelection();
			}
		}

		private class BreakfastMenuCategoryItemClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<AddBreakfastMenuCategoryActivity> weakActivity;

			public BreakfastMenuCategoryItemClickListener(AddBreakfastMenuCategoryActivity activity)
			{
				this.weakActivity = new WeakReference<AddBreakfastMenuCategoryActivity>(activity);
			}

			public void OnClick(View v)
			{
				this.weakActivity.TryGetTarget(out AddBreakfastMenuCategoryActivity activity);
				if (activity != null)
				{
					string categoryId = v.Tag.ToString();
					activity.HandleMenuCategoryTitleClicked(categoryId);
				}
			}
		}
	}
}