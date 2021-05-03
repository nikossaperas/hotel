using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Android.OS;
using Android.Views;
using Newtonsoft.Json;
using Android.Widget;
using System.Net.Http;
using System.Threading.Tasks;
using System.Reactive.Linq;
using System.Reactive.Concurrency;
using System.Text;
using System.Threading;
using Android.Content;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Activities;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Xamarin.Essentials;
using Framework.Common;
using Framework.Helpers;
using Hotel.Droid.Listeners;

namespace Hotel.Droid.Fragments
{
	public class MealRequestMonitorMenuFragment : AbstractFragment
	{
		private IDisposable clickSubmitObservable;
		private IDisposable clickCancelObservable;
		private IDisposable clickAddObservable;
		private RecyclerView mealMenuItemsRecycler;
		private GetMealMenuTask getMealMenuTask;
		private SubmitMealMenuTask submitMenuMenuTask;
		private ProgressBar progressBar;
		private ProgressBar SubmitProgressBar;
		private TextView txtMessage;
		private Button submitButton;
		private Button cancelButton;
		private MarginItemDecoration itemDecoration;
		private FloatingActionButton addFab;
		private List<MealMenuItemFlatModel> mealMenuCategories;

		public MealRequestMonitorMenuFragment()
		{
			// Required empty public constructor
			this.Arguments = new Bundle();
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_meal_requests_monitor_menu, container, false);
		}

		public void Init()
		{
			this.mealMenuItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.meal_request_monitor_menu_recyclerView);
			this.progressBar = this.View.FindViewById<ProgressBar>(Resource.Id.meal_request_monitor_menu_progressbar_loading);
			this.SubmitProgressBar = this.View.FindViewById<ProgressBar>(Resource.Id.meal_request_monitor_menu_submit_progress);
			this.txtMessage = this.View.FindViewById<TextView>(Resource.Id.meal_request_monitor_menu_txt_message);
			this.cancelButton = this.View.FindViewById<Button>(Resource.Id.meal_request_monitor_menu_cancel_button);
			this.submitButton = this.View.FindViewById<Button>(Resource.Id.meal_request_monitor_menu_submit_button);
			this.addFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.meal_request_monitor_menu_add_fab);

			if (this.mealMenuItemsRecycler == null || this.progressBar == null || this.SubmitProgressBar == null
				|| this.txtMessage == null || this.cancelButton == null || this.submitButton == null ||
				this.addFab == null)
				return;

			this.mealMenuItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));
			this.mealMenuItemsRecycler.SetAdapter(null);

			if (this.itemDecoration != null)
				this.mealMenuItemsRecycler.RemoveItemDecoration(this.itemDecoration);

			this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
			this.mealMenuItemsRecycler.AddItemDecoration(itemDecoration);

			//Hide the recycler
			this.mealMenuItemsRecycler.Visibility = ViewStates.Gone;

			//Show the loader
			this.progressBar.Visibility = ViewStates.Visible;

			this.SubmitProgressBar.Visibility = ViewStates.Gone;

			//Hide the textView

			this.txtMessage.Visibility = ViewStates.Gone;

			clickSubmitObservable?.Dispose();
			clickSubmitObservable = Observable.FromEventPattern(
					handler => this.submitButton.Click += handler,
					handler => this.submitButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext:
					(obj) =>
					{
						SubmitUpdatedMenu();
					});


			clickCancelObservable?.Dispose();
			clickCancelObservable = Observable.FromEventPattern(
					handler => this.cancelButton.Click += handler,
					handler => this.cancelButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) => { Cancel(); });


			this.addFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });
			clickAddObservable?.Dispose();
			clickAddObservable = Observable.FromEventPattern(
					handler => this.addFab.Click += handler,
					handler => this.addFab.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext: (obj) => { Add(); });

			//Make an Async call to get the model from the server
			this.getMealMenuTask = new GetMealMenuTask(this);
			this.getMealMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void Add()
		{
			Intent addMenuItemIntent = new Intent(this.Context, typeof(AddMenuItemActivity));
			this.Activity.StartActivity(addMenuItemIntent);
		}

		private void Cancel()
		{
			Init();
		}

		public void SubmitUpdatedMenu()
		{
			this.SubmitProgressBar.Visibility = ViewStates.Visible;
			this.submitMenuMenuTask = new SubmitMealMenuTask(this, (this.mealMenuItemsRecycler.GetAdapter() as MealRequestsMonitorMenuAdapter)?.GetModel(), this.mealMenuCategories);
			this.submitMenuMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleMealMenuModel(MealMenu menu, string message)
		{
			if (menu != null && string.IsNullOrEmpty(message))
			{
				ApplyModel(menu);
				//Hide the loader
				this.progressBar.Visibility = ViewStates.Gone;

				//Show the Recycler
				this.mealMenuItemsRecycler.Visibility = ViewStates.Visible;

				//Hide the message
				this.txtMessage.Visibility = ViewStates.Gone;
			}
			else
			{
				//Hide the loader
				this.progressBar.Visibility = ViewStates.Gone;

				//Show the massage
				this.txtMessage.Text = message;
				this.txtMessage.Visibility = ViewStates.Visible;
			}
		}

		public void ApplyModel(MealMenu menu)
		{
			List<MealMenuItemFlatModel> menuFlatModel = new List<MealMenuItemFlatModel>();
			IOrderedEnumerable<MealMenuItemFlatModel> models = menu.ToMealMenuItemFlatModels().OrderBy(x => x.Order);
			menuFlatModel.AddRange(models);

			this.mealMenuCategories = new List<MealMenuItemFlatModel>();
			this.mealMenuCategories.AddRange(menu.ToMealMenuItemFlatModels().Where(item => item.IsCategory));

			MealRequestsMonitorMenuAdapter adapter = new MealRequestsMonitorMenuAdapter(menuFlatModel);
			adapter.SetListener(new MealRequestMonitorMenuItemClickListener(this.mealMenuItemsRecycler, this));
			this.mealMenuItemsRecycler.SetAdapter(adapter);
			adapter.NotifyDataSetChanged();
		}

		public void HandleDeleteButtonViewClick(string id)
		{
			MealRequestsMonitorMenuAdapter adapter = this.mealMenuItemsRecycler.GetAdapter() as MealRequestsMonitorMenuAdapter;
			int modelItemPosition = adapter.GetModel().FindIndex(item => item.Id == id);
			adapter.RemoveModelItem(modelItemPosition);
			adapter.NotifyItemRemoved(modelItemPosition);
		}

		public void HandleIsAvailableChange(string id, bool isAvailable)
		{
			MealRequestsMonitorMenuAdapter adapter = this.mealMenuItemsRecycler.GetAdapter() as MealRequestsMonitorMenuAdapter;
			int modelItemPosition = adapter.GetModel().FindIndex(item => item.Id == id);
			MealMenuItemFlatModel modelItem = adapter.GetModel().FirstOrDefault(item => item.Id == id);
			modelItem.IsAvailable = isAvailable;
			adapter.NotifyItemChanged(modelItemPosition);
		}

		public void DisposeSubscriptions()
		{
			this.getMealMenuTask?.Cancel(true);
			this.submitMenuMenuTask?.Cancel(true);

			this.mealMenuItemsRecycler?.GetAdapter()?.Dispose();
			this.mealMenuItemsRecycler?.SetLayoutManager(null);
			this.mealMenuItemsRecycler?.SetAdapter(null);

			clickCancelObservable?.Dispose();
			clickSubmitObservable?.Dispose();
			clickAddObservable?.Dispose();
		}

		public void HandlePostMealMenuModel(bool success, string message)
		{
			this.SubmitProgressBar.Visibility = ViewStates.Gone;

			UIHelper.ShowSnackBar(this.Activity, success ? GetString(Resource.String.MealRequestMenuUpdated) : this.Activity.GetString(Resource.String.general_error), Snackbar.LengthLong);
			Init();
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public override void OnResume()
		{
			Init();
			base.OnResume();
		}

		private class GetMealMenuTask : AsyncTask
		{
			private WeakReference<MealRequestMonitorMenuFragment> weakFragment;
			private MealMenu mealMenuModel;
			private string message;

			public GetMealMenuTask(MealRequestMonitorMenuFragment fragment)
			{
				this.weakFragment = new WeakReference<MealRequestMonitorMenuFragment>(fragment);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> GetMealMenuModel = async () =>
					{
						HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetMealMenuUrl());
						this.mealMenuModel = JsonConvert.DeserializeObject<MealMenu>(resultsresponse.Content.ReadAsStringAsync().Result);
					};

					GetMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this.weakFragment.TryGetTarget(out MealRequestMonitorMenuFragment fragment);
					if (fragment != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this.message = fragment.Activity.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this.message = fragment.Activity.GetString(Resource.String.general_error);
						}
					}
				}
				finally
				{
					httpClient?.Dispose();
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakFragment.TryGetTarget(out MealRequestMonitorMenuFragment fragment);
				fragment?.HandleMealMenuModel(this.mealMenuModel, this.message);
			}
		}

		private class SubmitMealMenuTask : AsyncTask
		{
			private WeakReference<MealRequestMonitorMenuFragment> weakFragment;
			private List<MealMenuItemFlatModel> mealMenuModel;
			private List<MealMenuItemFlatModel> mealMenuCategories;
			private string message;
			private bool success;

			public SubmitMealMenuTask(MealRequestMonitorMenuFragment fragment, List<MealMenuItemFlatModel> menu, List<MealMenuItemFlatModel> categories)
			{
				this.weakFragment = new WeakReference<MealRequestMonitorMenuFragment>(fragment);
				this.mealMenuModel = menu;
				this.mealMenuCategories = categories;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> PostMealMenuModel = async () =>
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string partnerToken = await SecureStorage.GetAsync("PartnerToken");
						httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

						MealMenu mealMenu = new MealMenu
						{
							MenuCategories = MealMenu.FromMealMenuFlatModel(this.mealMenuModel, this.mealMenuCategories),
							Version = string.Empty
						};

						string jsonContent = JsonConvert.SerializeObject(mealMenu);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage resultsResponse = await httpClient.PostAsync(Urls.GetPostMealMenuUrl(), content);

						if (resultsResponse.IsSuccessStatusCode)
						{
							this.success = true;
						}
						else
						{
							this.success = false;
							throw new Exception();
						}
					};

					PostMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this.weakFragment.TryGetTarget(out MealRequestMonitorMenuFragment fragment);
					if (fragment != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this.message = fragment.Activity.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this.message = fragment.Activity.GetString(Resource.String.general_error);
						}
					}
				}
				finally
				{
					httpClient?.Dispose();
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this.weakFragment.TryGetTarget(out MealRequestMonitorMenuFragment fragment);
				fragment?.HandlePostMealMenuModel(this.success, this.message);
			}
		}
	}
}