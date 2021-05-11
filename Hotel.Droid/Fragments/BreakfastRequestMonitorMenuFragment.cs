using System;
using System.Collections.Generic;
using System.Linq;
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
using Hotel.Droid.Interfaces;

namespace Hotel.Droid.Fragments
{
	public class BreakfastRequestMonitorMenuFragment: AbstractFragment,IBreakfastHandler
	{
		//TODO:Remove this Click Observables
		private IDisposable clickSubmitObservable;
		private IDisposable clickCancelObservable;
		private IDisposable clickAddObservable;
		private RecyclerView breakfastMenuItemsRecycler;
		private GetBreakfastMenuTask getbreakfastMenuTask;
		private SubmitBreakfastMenuTask submitMenuMenuTask;
		private ProgressBar progressBar;
		private ProgressBar SubmitProgressBar;
		private TextView txtMessage;
		private Button submitButton;
		private Button cancelButton;
		private MarginItemDecoration itemDecoration;
		private FloatingActionButton addFab;
		private List<BreakfastMenuItemFlatModel> breakfastMenuCategories;

		public BreakfastRequestMonitorMenuFragment()
		{
			// Required empty public constructor
			this.Arguments = new Bundle();
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_breakfast_requests_monitor_menu, container, false);
		}

		public void Init()
		{
			this.breakfastMenuItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.breakfast_request_monitor_menu_recyclerView);
			this.progressBar = this.View.FindViewById<ProgressBar>(Resource.Id.breakfast_request_monitor_menu_progressbar_loading);
			this.SubmitProgressBar = this.View.FindViewById<ProgressBar>(Resource.Id.breakfast_request_monitor_menu_submit_progress);
			this.txtMessage = this.View.FindViewById<TextView>(Resource.Id.breakfast_request_monitor_menu_txt_message);
			this.cancelButton = this.View.FindViewById<Button>(Resource.Id.breakfast_request_monitor_menu_cancel_button);
			this.submitButton = this.View.FindViewById<Button>(Resource.Id.breakfast_request_monitor_menu_submit_button);
			this.addFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.breakfast_request_monitor_menu_add_fab);

			if (this.breakfastMenuItemsRecycler == null || this.progressBar == null || this.SubmitProgressBar == null
				|| this.txtMessage == null || this.cancelButton == null || this.submitButton == null ||
				this.addFab == null)
				return;

			this.breakfastMenuItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));
			this.breakfastMenuItemsRecycler.SetAdapter(null);

			if (this.itemDecoration != null)
				this.breakfastMenuItemsRecycler.RemoveItemDecoration(this.itemDecoration);

			this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
			this.breakfastMenuItemsRecycler.AddItemDecoration(itemDecoration);

			//Hide the recycler
			this.breakfastMenuItemsRecycler.Visibility = ViewStates.Gone;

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
			this.getbreakfastMenuTask = new GetBreakfastMenuTask(this);
			this.getbreakfastMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void Add()
		{
			Intent addMenuItemIntent = new Intent(this.Context, typeof(AddBreakfastMenuItemActivity));
			this.Activity.StartActivity(addMenuItemIntent);
		}

		private void Cancel()
		{
			Init();
		}

		public void SubmitUpdatedMenu()
		{
			this.SubmitProgressBar.Visibility = ViewStates.Visible;
			this.submitMenuMenuTask = new SubmitBreakfastMenuTask(this, (this.breakfastMenuItemsRecycler.GetAdapter() as BreakfastRequestsMonitorMenuAdapter)?.GetModel(), this.breakfastMenuCategories);
			this.submitMenuMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleBreakfastMenuModel(BreakfastMenu menu, string message)
		{
			if (menu != null && string.IsNullOrEmpty(message))
			{
				ApplyModel(menu);
				//Hide the loader
				this.progressBar.Visibility = ViewStates.Gone;

				//Show the Recycler
				this.breakfastMenuItemsRecycler.Visibility = ViewStates.Visible;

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

		public void ApplyModel(BreakfastMenu menu)
		{
			List<BreakfastMenuItemFlatModel> menuFlatModel = new List<BreakfastMenuItemFlatModel>();
			IOrderedEnumerable<BreakfastMenuItemFlatModel> models = menu.ToBreakfastMenuItemFlatModels().OrderBy(x => x.Order);
			menuFlatModel.AddRange(models);

			this.breakfastMenuCategories = new List<BreakfastMenuItemFlatModel>();
			this.breakfastMenuCategories.AddRange(menu.ToBreakfastMenuItemFlatModels().Where(item => item.IsCategory));

			BreakfastRequestsMonitorMenuAdapter adapter = new BreakfastRequestsMonitorMenuAdapter(menuFlatModel);
			adapter.SetListener(new BreakfastRequestMonitorMenuItemClickListener(this.breakfastMenuItemsRecycler, this));
			this.breakfastMenuItemsRecycler.SetAdapter(adapter);
			adapter.NotifyDataSetChanged();
		}

		public void HandleDeleteButtonViewClick(string id)
		{
			BreakfastRequestsMonitorMenuAdapter adapter = this.breakfastMenuItemsRecycler.GetAdapter() as BreakfastRequestsMonitorMenuAdapter;
			int modelItemPosition = adapter.GetModel().FindIndex(item => item.Id == id);
			adapter.RemoveModelItem(modelItemPosition);
			adapter.NotifyItemRemoved(modelItemPosition);
		}

		public void HandleIsAvailableChange(string id, bool isAvailable)
		{
			BreakfastRequestsMonitorMenuAdapter adapter = this.breakfastMenuItemsRecycler.GetAdapter() as BreakfastRequestsMonitorMenuAdapter;
			int modelItemPosition = adapter.GetModel().FindIndex(item => item.Id == id);
			BreakfastMenuItemFlatModel modelItem = adapter.GetModel().FirstOrDefault(item => item.Id == id);
			modelItem.IsAvailable = isAvailable;
			adapter.NotifyItemChanged(modelItemPosition);
		}

		public void DisposeSubscriptions()
		{
			this.getbreakfastMenuTask?.Cancel(true);
			this.submitMenuMenuTask?.Cancel(true);

			this.breakfastMenuItemsRecycler?.GetAdapter()?.Dispose();
			this.breakfastMenuItemsRecycler?.SetLayoutManager(null);
			this.breakfastMenuItemsRecycler?.SetAdapter(null);

			clickCancelObservable?.Dispose();
			clickSubmitObservable?.Dispose();
			clickAddObservable?.Dispose();
		}

		public void HandlePostbreakfastMenuModel(bool success, string message)
		{
			this.SubmitProgressBar.Visibility = ViewStates.Gone;

			UIHelper.ShowSnackBar(this.Activity, success ? GetString(Resource.String.BreakfastRequestMenuUpdated) : this.Activity.GetString(Resource.String.general_error), Snackbar.LengthLong);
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

		public void HandleBreakfastMenuVersion(string version)
		{
			
		}

		private class SubmitBreakfastMenuTask : AsyncTask
		{
			private WeakReference<BreakfastRequestMonitorMenuFragment> weakFragment;
			private List<BreakfastMenuItemFlatModel> breakfastMenuModel;
			private List<BreakfastMenuItemFlatModel> breakfastMenuCategories;
			private string message;
			private bool success;

			public SubmitBreakfastMenuTask(BreakfastRequestMonitorMenuFragment fragment, List<BreakfastMenuItemFlatModel> menu, List<BreakfastMenuItemFlatModel> categories)
			{
				this.weakFragment = new WeakReference<BreakfastRequestMonitorMenuFragment>(fragment);
				this.breakfastMenuModel = menu;
				this.breakfastMenuCategories = categories;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> PostbreakfastMenuModel = async () =>
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string partnerToken = await SecureStorage.GetAsync("PartnerToken");
						httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

						BreakfastMenu breakfastMenu = new BreakfastMenu
						{
							MenuCategories = BreakfastMenu.FromBreakfastMenuFlatModel(this.breakfastMenuModel, this.breakfastMenuCategories),
							Version = string.Empty
						};

						string jsonContent = JsonConvert.SerializeObject(breakfastMenu);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage resultsResponse = await httpClient.PostAsync(Urls.GetPostBreakfastMenuUrl(), content);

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

					PostbreakfastMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this.weakFragment.TryGetTarget(out BreakfastRequestMonitorMenuFragment fragment);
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
				this.weakFragment.TryGetTarget(out BreakfastRequestMonitorMenuFragment fragment);
				fragment?.HandlePostbreakfastMenuModel(this.success, this.message);
			}
		}
	}
}