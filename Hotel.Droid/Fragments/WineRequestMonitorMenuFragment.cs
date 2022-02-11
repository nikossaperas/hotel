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
using System.Text;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Xamarin.Essentials;
using Framework.Helpers;
using Hotel.Droid.Listeners;
using Android.Content;
using Hotel.Droid.Activities;
using Hotel.Droid.Services;

namespace Hotel.Droid.Fragments
{
	public class WineRequestMonitorMenuFragment : AbstractFragment
	{
		private RecyclerView WineMenuItemsRecycler;
		private GetWineMenuTask getWineMenuTask;
		private SubmitWineMenuTask submitMenuMenuTask;
		private ProgressBar progressBar;
		private ProgressBar SubmitProgressBar;
		private TextView txtMessage;
		private Button submitButton;
		private Button cancelButton;
		private MarginItemDecoration itemDecoration;
		private FloatingActionButton addFab;
		private List<WineMenuItemFlatModel> WineMenuCategories;

		public WineRequestMonitorMenuFragment()
		{
			// Required empty public constructor
			this.Arguments = new Bundle();
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			return inflater.Inflate(Resource.Layout.fragment_wine_requests_monitor_menu, container, false);
		}

		public void Init()
		{
			this.WineMenuItemsRecycler = this.View.FindViewById<RecyclerView>(Resource.Id.wine_request_monitor_menu_recyclerView);
			this.progressBar = this.View.FindViewById<ProgressBar>(Resource.Id.wine_request_monitor_menu_progressbar_loading);
			this.SubmitProgressBar = this.View.FindViewById<ProgressBar>(Resource.Id.wine_request_monitor_menu_submit_progress);
			this.txtMessage = this.View.FindViewById<TextView>(Resource.Id.wine_request_monitor_menu_txt_message);
			this.cancelButton = this.View.FindViewById<Button>(Resource.Id.wine_request_monitor_menu_cancel_button);
			this.submitButton = this.View.FindViewById<Button>(Resource.Id.wine_request_monitor_menu_submit_button);
			this.addFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.wine_request_monitor_menu_add_fab);

			if (this.WineMenuItemsRecycler == null || this.progressBar == null || this.SubmitProgressBar == null
				|| this.txtMessage == null || this.cancelButton == null || this.submitButton == null ||
				this.addFab == null)
				return;

			this.WineMenuItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));
			this.WineMenuItemsRecycler.SetAdapter(null);

			if (this.itemDecoration != null)
				this.WineMenuItemsRecycler.RemoveItemDecoration(this.itemDecoration);

			this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
			this.WineMenuItemsRecycler.AddItemDecoration(itemDecoration);

			//Hide the recycler
			this.WineMenuItemsRecycler.Visibility = ViewStates.Gone;

			//Show the loader
			this.progressBar.Visibility = ViewStates.Visible;

			this.SubmitProgressBar.Visibility = ViewStates.Gone;

			//Hide the textView
			this.txtMessage.Visibility = ViewStates.Gone;
						
			this.addFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{
			//Make an Async call to get the model from the server
			this.getWineMenuTask = new GetWineMenuTask(this);
			this.getWineMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private void AddFab_Click(object sender, EventArgs e)
		{
			Add();
		}

		private void CancelButton_Click(object sender, EventArgs e)
		{
			Cancel();
		}

		private void SubmitButton_Click(object sender, EventArgs e)
		{
			SubmitUpdatedMenu();
		}

		private void Add()
		{	
			Intent addMenuItemIntent = new Intent(this.Context, typeof(AddBarMenuItemActivity));
			this.Activity.StartActivity(addMenuItemIntent);
		}

		private void Cancel()
		{
			Init();
		}

		public void SubmitUpdatedMenu()
		{
			this.SubmitProgressBar.Visibility = ViewStates.Visible;
			this.submitMenuMenuTask = new SubmitWineMenuTask(this, (this.WineMenuItemsRecycler.GetAdapter() as WineRequestsMonitorMenuAdapter)?.GetModel(), this.WineMenuCategories);
			this.submitMenuMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		public void HandleWineMenuModel(WineMenu menu, string message)
		{
			if (menu != null && string.IsNullOrEmpty(message))
			{
				//Add the menu in the cache so that AddBarMenuItemActivity can access it
				ServicesProvider.Cache.SetInMemoryCache("BarRequestMonitor_BarProductsMenu", JsonConvert.SerializeObject(BarProducts.FromWineMenu(menu)), TimeSpan.FromDays(365));

				ApplyModel(menu);
				//Hide the loader
				this.progressBar.Visibility = ViewStates.Gone;

				//Show the Recycler
				this.WineMenuItemsRecycler.Visibility = ViewStates.Visible;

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

		public void ApplyModel(WineMenu menu)
		{
			List<WineMenuItemFlatModel> menuFlatModel = new List<WineMenuItemFlatModel>();
			IOrderedEnumerable<WineMenuItemFlatModel> models = menu.ToWineMenuItemFlatModels().OrderBy(x => x.Order);
			menuFlatModel.AddRange(models);

			this.WineMenuCategories = new List<WineMenuItemFlatModel>();
			this.WineMenuCategories.AddRange(menu.ToWineMenuItemFlatModels().Where(item => item.IsCategory));

			WineRequestsMonitorMenuAdapter adapter = new WineRequestsMonitorMenuAdapter(menuFlatModel);
			adapter.SetListener(new WineRequestMonitorMenuItemClickListener(this.WineMenuItemsRecycler, this));
			this.WineMenuItemsRecycler.SetAdapter(adapter);
			adapter.NotifyDataSetChanged();
		}

		public void HandleDeleteButtonViewClick(string id)
		{
			WineRequestsMonitorMenuAdapter adapter = this.WineMenuItemsRecycler.GetAdapter() as WineRequestsMonitorMenuAdapter;
			int modelItemPosition = adapter.GetModel().FindIndex(item => item.Id == id);
			adapter.RemoveModelItem(modelItemPosition);
			adapter.NotifyItemRemoved(modelItemPosition);
		}

		public void HandleIsAvailableChange(string id, bool isAvailable)
		{
			WineRequestsMonitorMenuAdapter adapter = this.WineMenuItemsRecycler.GetAdapter() as WineRequestsMonitorMenuAdapter;
			int modelItemPosition = adapter.GetModel().FindIndex(item => item.Id == id);
			WineMenuItemFlatModel modelItem = adapter.GetModel().FirstOrDefault(item => item.Id == id);
			modelItem.IsAvailable = isAvailable;
			adapter.NotifyItemChanged(modelItemPosition);
		}

		private void BindSubscriptions()
		{
			this.submitButton.Click -= SubmitButton_Click;
			this.submitButton.Click += SubmitButton_Click;

			this.cancelButton.Click -= CancelButton_Click;
			this.cancelButton.Click += CancelButton_Click;
			
			this.addFab.Click -= AddFab_Click;
			this.addFab.Click += AddFab_Click;
		}

		public void DisposeSubscriptions()
		{
			this.getWineMenuTask?.Cancel(true);
			this.submitMenuMenuTask?.Cancel(true);

			this.WineMenuItemsRecycler?.GetAdapter()?.Dispose();
			this.WineMenuItemsRecycler?.SetLayoutManager(null);
			this.WineMenuItemsRecycler?.SetAdapter(null);

			this.cancelButton.Click -= CancelButton_Click;
			this.submitButton.Click -= SubmitButton_Click;
			this.addFab.Click -= AddFab_Click;
		}

		public void HandlePostWineMenuModel(bool success, string message)
		{
			this.SubmitProgressBar.Visibility = ViewStates.Gone;

			UIHelper.ShowSnackBar(this.Activity, success ? GetString(Resource.String.WineRequestMenuUpdated) : this.Activity.GetString(Resource.String.general_error), Snackbar.LengthLong);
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

		private class SubmitWineMenuTask : AsyncTask
		{
			private WeakReference<WineRequestMonitorMenuFragment> weakFragment;
			private List<WineMenuItemFlatModel> WineMenuModel;
			private List<WineMenuItemFlatModel> WineMenuCategories;
			private string message;
			private bool success;

			public SubmitWineMenuTask(WineRequestMonitorMenuFragment fragment, List<WineMenuItemFlatModel> menu, List<WineMenuItemFlatModel> categories)
			{
				this.weakFragment = new WeakReference<WineRequestMonitorMenuFragment>(fragment);
				this.WineMenuModel = menu;
				this.WineMenuCategories = categories;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> PostWineMenuModel = async () =>
					{
						string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

						string partnerToken = await SecureStorage.GetAsync("PartnerToken");
						httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

						WineMenu wineMenu = new WineMenu
						{
							MenuCategories = WineMenu.FromWineMenuFlatModel(this.WineMenuModel, this.WineMenuCategories)							
						};

						string jsonContent = JsonConvert.SerializeObject(BarProducts.FromWineMenu(wineMenu));
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage resultsResponse = await httpClient.PostAsync(Urls.GetPostBarMenuUrl(), content);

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

					PostWineMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this.weakFragment.TryGetTarget(out WineRequestMonitorMenuFragment fragment);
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
				this.weakFragment.TryGetTarget(out WineRequestMonitorMenuFragment fragment);
				fragment?.HandlePostWineMenuModel(this.success, this.message);
			}
		}

		private class GetWineMenuTask : AsyncTask
		{
			private WeakReference<WineRequestMonitorMenuFragment> weakWineHandler;
			private WineMenu WineMenuModel;
			private string message;

			public GetWineMenuTask(WineRequestMonitorMenuFragment WineHandler)
			{
				this.weakWineHandler = new WeakReference<WineRequestMonitorMenuFragment>(WineHandler);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> GetMealMenuModel = async () =>
					{
						HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetBarProductsUrl());

						string menuJsonString = resultsresponse.Content.ReadAsStringAsync().Result;

						BarProducts barProducts = JsonConvert.DeserializeObject<BarProducts>(menuJsonString);
					
						this.WineMenuModel = barProducts.ToWineMenu();
					};

					GetMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					//No internet connection
					if (ex.InnerException is Java.Net.UnknownHostException)
					{
						this.message = HotelApplication.Instance?.BaseContext?.GetString(Resource.String.no_internet_error);
					}
					//Any other error
					else
					{
						this.message = HotelApplication.Instance?.BaseContext?.GetString(Resource.String.general_error);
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
				this.weakWineHandler.TryGetTarget(out WineRequestMonitorMenuFragment WineHandler);
				WineHandler?.HandleWineMenuModel(this.WineMenuModel, this.message);
			}
		}
	}
}