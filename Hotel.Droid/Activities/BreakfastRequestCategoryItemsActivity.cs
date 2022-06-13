using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using AndroidX.RecyclerView.Widget;
using Hotel.Droid.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Models;
using Hotel.Droid.Adapters;
using Android.Widget;
using Hotel.Droid.Fragments;
using System.Reactive.Linq;
using AndroidX.ConstraintLayout.Widget;
using Google.Android.Material.FloatingActionButton;
using Hotel.Droid.Helpers;
using Framework.Common;
using Android.Content;
using Xamarin.Essentials;
using Firebase.Database;
using Hotel.Droid.Interfaces;
using Hotel.Droid.Listeners;
using Google.Android.Material.Snackbar;
using System.Threading.Tasks;
using Framework.Helpers;
using System.Net.Http;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;

namespace Hotel.Droid.Activities
{
	[Activity(WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
	public class BreakfastRequestCategoryItemsActivity : AbstractActivity, IBreakfastHandler
	{
		private RecyclerView BreakfastRequestCategoryItemsRecycler { get; set; }
		private BreakfastRequestItemBottomSheetDialogFragment BreakfastRequestItemBottomSheetDialogFragment { get; set; }
		private ConstraintLayout BasketConstraintLayout { get; set; }
		private TextView BasketCountBadge { get; set; }
		private FloatingActionButton GoToBasketButton { get; set; }
		private ClickRegulator GoToBasketClickRegulator { get; set; }		
		private string CategoryId { get; set; }
		private IDisposable BasketSubscription { get; set; }
		private IValueEventListener FirebaseBreakfastVersionChildEventListener { get; set; }
		private Query FirebaseBreakfastVersionQuery { get; set; }	
		private AlertDialog dialog;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_breakfast_request_category_items);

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

		public void Init()
		{
			this.CategoryId = this.Intent?.GetStringExtra("CategoryId");

			if (string.IsNullOrEmpty(this.CategoryId) || ServicesProvider.BreakfastRequestBasket.IsBreakfastRequestCompleted)
				Finish();

			this.ParentView = this.FindViewById<ConstraintLayout>(Resource.Id.activity_breakfast_request_category_items_constraint_layout);

			string categoryTitle = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu()?.FirstOrDefault(i => i.IsCategory && i.Id == this.CategoryId)?.Title;
			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = categoryTitle;

			this.BreakfastRequestCategoryItemsRecycler = this.FindViewById<RecyclerView>(Resource.Id.activity_breakfast_request_category_items_recyclerView);
			this.BasketConstraintLayout = this.FindViewById<ConstraintLayout>(Resource.Id.activity_breakfast_request_category_items_fab_constraint);
			this.BasketCountBadge = this.FindViewById<TextView>(Resource.Id.activity_breakfast_request_category_items_fab_badge);
			this.GoToBasketButton = this.FindViewById<FloatingActionButton>(Resource.Id.activity_breakfast_request_category_items_go_to_basket_fab);

			if (this.BreakfastRequestCategoryItemsRecycler == null || this.BasketConstraintLayout == null || this.BasketCountBadge == null || this.GoToBasketButton == null)
				return;

			List<BreakfastMenuItemFlatModel> categoryItems = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu()?
				.Where(i => i.IsCategory == false && i.CategoryId == this.CategoryId)?
				.Select(i => i.GetCopy())?.ToList();

			if (this.BreakfastRequestCategoryItemsRecycler.GetLayoutManager() == null)
				this.BreakfastRequestCategoryItemsRecycler.SetLayoutManager(new LinearLayoutManager(this, LinearLayoutManager.Vertical, false));

			this.BreakfastRequestCategoryItemsRecycler.SaveEnabled = true;

			if (this.BreakfastRequestCategoryItemsRecycler.GetAdapter() == null)
			{
				this.BreakfastRequestCategoryItemsRecycler.SetAdapter(new BreakfastRequestCategoryItemsAdapter(categoryItems, ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion()));
				(this.BreakfastRequestCategoryItemsRecycler.GetAdapter() as BreakfastRequestCategoryItemsAdapter).SetItemClickListener(new CategoryItemClickListener(this));
				this.BreakfastRequestCategoryItemsRecycler.SmoothScrollToPosition(0);
			}
			else
			{
				(this.BreakfastRequestCategoryItemsRecycler.GetAdapter() as BreakfastRequestCategoryItemsAdapter).SetModel(categoryItems, ServicesProvider.BreakfastRequestBasket.GetBreakfastMenuVersion());
				this.BreakfastRequestCategoryItemsRecycler.GetAdapter().NotifyDataSetChanged();
				(this.BreakfastRequestCategoryItemsRecycler.GetAdapter() as BreakfastRequestCategoryItemsAdapter).SetItemClickListener(new CategoryItemClickListener(this));
			}

			this.GoToBasketButton.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(),
				new int[]
				{
						   UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor(),
						   UIHelper.GetTransparentColor(),  UIHelper.GetTransparentColor()
				});

			//Hide the keyboard
			this.HideKeyboard();

			UpdateBasketButton();
			BindSubscriptions();
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutString("CategoryId", this.CategoryId);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private void BindSubscriptions()
		{
			this.GoToBasketClickRegulator = new ClickRegulator();
			this.GoToBasketButton.Click += GoToBasketButton_Click;	

			//Create Basket subscription
			this.BasketSubscription?.Dispose();

			this.BasketSubscription = ServicesProvider.BreakfastRequestBasket.Notifications.Subscribe(onNext: (obj) =>
			{
				MainThread.BeginInvokeOnMainThread(() =>
				{
					   UpdateBasketButton();
				});
			});

			//Create Breakfast Menu Firebase Listener
			if (this.FirebaseBreakfastVersionChildEventListener != null)
				this.FirebaseBreakfastVersionQuery?.RemoveEventListener(this.FirebaseBreakfastVersionChildEventListener);

			if (this.FirebaseBreakfastVersionQuery == null)
				this.FirebaseBreakfastVersionQuery = ServicesProvider.FirebaseClient.Instance.GetReference("BreakfastMenu/Version");

			this.FirebaseBreakfastVersionChildEventListener = new BreakfastMenuVersionListener(this);
			this.FirebaseBreakfastVersionQuery.AddValueEventListener(this.FirebaseBreakfastVersionChildEventListener);
		}

		private void GoToBasketButton_Click(object sender, EventArgs e)
		{
			if (this.GoToBasketClickRegulator.GetAndSet(nameof(GoToBasketButton_Click)))
				return;

			Intent mealRequestItemDetailsActivity = new Intent(this, typeof(BreakfastRequestBasketActivity));
			this.StartActivity(mealRequestItemDetailsActivity);
		}

		public void UpdateBasketButton()
		{
			int breakfastItemCount = ServicesProvider.BreakfastRequestBasket.GetBasketCount();
			if (breakfastItemCount == 0)
			{
				//Hide the basket
				this.BasketConstraintLayout.Visibility = ViewStates.Invisible;
			}
			else
			{
				//Set the bakset items count			
				this.BasketConstraintLayout.Visibility = ViewStates.Visible;
				this.BasketCountBadge.Text = breakfastItemCount.ToString();
			}
		}

		public void DisposeSubscriptions()
		{
			if (FirebaseBreakfastVersionChildEventListener != null)
				FirebaseBreakfastVersionQuery?.RemoveEventListener(FirebaseBreakfastVersionChildEventListener);

			FirebaseBreakfastVersionChildEventListener = null;
			FirebaseBreakfastVersionQuery = null;

			this.GoToBasketClickRegulator?.Dispose();
			this.GoToBasketClickRegulator = null;

			this.GoToBasketButton.Click -= GoToBasketButton_Click;			

			this.BasketSubscription?.Dispose();

			this.BreakfastRequestItemBottomSheetDialogFragment?.Dismiss();
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		protected override void OnDestroy()
		{
			(this.BreakfastRequestCategoryItemsRecycler?.GetAdapter() as IHotelAdapter)?.Destroy();
			this.BreakfastRequestCategoryItemsRecycler?.GetAdapter()?.Dispose();
			this.BreakfastRequestCategoryItemsRecycler?.SetAdapter(null);

			base.OnDestroy();
		}

		public void CategoryItemClick(string itemId)
		{
			if (this.BreakfastRequestItemBottomSheetDialogFragment?.IsAdded ?? false)
				return;

			BreakfastMenuItemFlatModel item = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu().FirstOrDefault(i => i.Id == itemId);

			if (item.IsAvailable)
			{
				MainThread.BeginInvokeOnMainThread(async () =>
				{
					if (await IsVerifiedUser())
					{
						this.BreakfastRequestItemBottomSheetDialogFragment = new BreakfastRequestItemBottomSheetDialogFragment(itemId);
						this.BreakfastRequestItemBottomSheetDialogFragment.Show(this.SupportFragmentManager, itemId);
					}
				});
			}
			else
			{
				UIHelper.ShowSnackBar(this, this.GetString(Resource.String.CategoryItemNotAvailiable), Snackbar.LengthLong, this.ParentView);
			}
		}

		private async Task<bool> IsVerifiedUser()
		{
			if (!(await ServicesProvider.Account.ValidReservation()))
			{
				if (this.dialog != null && this.dialog.IsShowing) { }
				else
				{
					this.dialog?.Dismiss();
					this.dialog = UIHelper.GetAlert(this, Constants.HotelName, GetString(Resource.String.NotLoggedInText));
					this.dialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
					this.dialog.SetCancelable(false);
					if (UIHelper.IsActivityVisible(this))
						this.dialog.Show();
				}
				return false;
			}
			else if (await ServicesProvider.Account.IsCurrentDateOutsideReservationDates())
			{
				if (this.dialog != null && this.dialog.IsShowing) { }
				else
				{
					this.dialog?.Dismiss();
					this.dialog = UIHelper.GetAlert(this, Constants.HotelName, GetString(Resource.String.ExpiredReservation));
					this.dialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
					this.dialog.SetCancelable(false);
					if (UIHelper.IsActivityVisible(this))
						this.dialog.Show();
				}
				return false;
			}
			else
			{
				bool result = false;
				if (ServicesProvider.FirebaseClient.User == null)
				{
					await Task.Run(action: async () =>
					{
						await ServicesProvider.FirebaseClient.Authorize();

						MainThread.BeginInvokeOnMainThread(() =>
						{
							if (!UIHelper.IsActivityVisible(this))
							return;

							if (ServicesProvider.FirebaseClient.User == null)
							{
								if (this.dialog != null && this.dialog.IsShowing) { }
								else
								{
									this.dialog?.Dismiss();
									this.dialog = UIHelper.GetAlert(this, "Breakfast Request", GetString(Resource.String.general_error));
									this.dialog.SetButton((int)DialogButtonType.Positive, GetString(Resource.String.OK), (IDialogInterfaceOnClickListener)null);
									this.dialog.SetCancelable(false);
									if (UIHelper.IsActivityVisible(this))
										this.dialog.Show();
								}

								result = false;
							}
							else
							{
								result = true;
							}
						});
					});
				}
				else
				{
					result = true;
				}

				return result;
			}
		}

		public void HandleBreakfastMenuVersion(string newVersion)
		{
			if (!UIHelper.IsActivityVisible(this))
				return;

			if (string.IsNullOrEmpty(newVersion))
				return;

			string currentVersion = (this.BreakfastRequestCategoryItemsRecycler?.GetAdapter() as BreakfastRequestCategoryItemsAdapter)?.GetMenuVersion();

			if (currentVersion != newVersion)
			{
				//Make an Async call to get the model from the server
				Task.Run(async () => {
                    Tuple<BreakfastMenu, string> result = await GetBreakfastMenu();
					await MainThread.InvokeOnMainThreadAsync(() => {
						HandleBreakfastMenuModel(result.Item1, result.Item2);
					});
				});
			}
		}

		private async Task<Tuple<BreakfastMenu, string>> GetBreakfastMenu()
		{
			BreakfastMenu breakfastMenuModel = null;
			string message = null;

			HotelHttpClient httpClient = null;
			try
			{
				httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

				HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetBreakfastMenuUrl());

				string menuJsonString = resultsresponse.Content.ReadAsStringAsync().Result;

				ServicesProvider.Cache.Set(Enums.CacheItem.BreakfastMenu.ToString(), menuJsonString, TimeSpan.FromDays(360));

				breakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(menuJsonString);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);

				//No internet connection
				if (ex.InnerException is Java.Net.UnknownHostException)
				{
					message = HotelApplication.Instance?.BaseContext?.GetString(Resource.String.no_internet_error);
				}
				//Any other error
				else
				{
					message = HotelApplication.Instance?.BaseContext?.GetString(Resource.String.general_error);
				}
			}
			finally
			{
				httpClient?.Dispose();
			}

			return new Tuple<BreakfastMenu, string>(breakfastMenuModel, message);
		}

		public void HandleBreakfastMenuModel(BreakfastMenu menu, string message)
		{
			if (!UIHelper.IsActivityVisible(this))
				return;

			if (menu != null && string.IsNullOrEmpty(message))
			{
				ServicesProvider.BreakfastRequestBasket.SetMenuModel(menu.ToBreakfastMenuItemFlatModels(), menu.Version);

				BreakfastRequestCategoryItemsAdapter currentAdapter = (this.BreakfastRequestCategoryItemsRecycler?.GetAdapter() as BreakfastRequestCategoryItemsAdapter);

				if (currentAdapter == null)
					return;

				string newCategoryVersion = menu.MenuCategories.FirstOrDefault(c => c.Id == this.CategoryId)?.Version;
				string currentCategoryVersion = currentAdapter.GetCategoryVersion();

				if (string.IsNullOrEmpty(newCategoryVersion) || string.IsNullOrEmpty(currentCategoryVersion))
					return;

				if (currentCategoryVersion != newCategoryVersion)
				{
					List<BreakfastMenuItemFlatModel> categoryItems = ServicesProvider.BreakfastRequestBasket.GetBreakfastMenu()?
					.Where(i => i.IsCategory == false && i.CategoryId == this.CategoryId)?
					.Select(i => i.GetCopy())?.ToList();

					currentAdapter.SetModel(categoryItems, menu.Version);

					this.BreakfastRequestCategoryItemsRecycler.GetAdapter().NotifyDataSetChanged();

					UIHelper.ShowSnackBar(this, GetString(Resource.String.BreakfastRequestMenuUpdated), Snackbar.LengthShort);
				}
			}
		}

		private class CategoryItemClickListener : Java.Lang.Object, View.IOnClickListener
		{
			private WeakReference<BreakfastRequestCategoryItemsActivity> BreakfastRequestCategoryItemsWeakActivity;

			public CategoryItemClickListener(BreakfastRequestCategoryItemsActivity breakfastRequestCategoryItemsActivity)
			{
				this.BreakfastRequestCategoryItemsWeakActivity = new WeakReference<BreakfastRequestCategoryItemsActivity>(breakfastRequestCategoryItemsActivity);
			}

			public void OnClick(View v)
			{
				BreakfastRequestCategoryItemsActivity breakfastRequestCategoryItemsActivity;
				if (this.BreakfastRequestCategoryItemsWeakActivity.TryGetTarget(out breakfastRequestCategoryItemsActivity))
				{
					string categoryItemId = v.Tag.ToString();
					breakfastRequestCategoryItemsActivity.CategoryItemClick(categoryItemId);
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}
	}
}