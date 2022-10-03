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
using Android.Content;
using AndroidX.RecyclerView.Widget;
using Framework.Models;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Activities;
using Hotel.Droid.Adapters;
using Hotel.Droid.Helpers;
using Xamarin.Essentials;
using Framework.Helpers;
using Hotel.Droid.Listeners;
using Hotel.Droid.Services;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Droid.Fragments
{
    public class MealRequestMonitorMenuFragment : AbstractFragment
    {
        private RecyclerView mealMenuItemsRecycler;      
        private ProgressBar progressBar;
        private ProgressBar SubmitProgressBar;
        private TextView txtMessage;
        private Button submitButton;
        private Button cancelButton;
        private ClickRegulator ButtonsClickRegulator;
        private MarginItemDecoration itemDecoration;
        private FloatingActionButton addFab;
        private FloatingActionButton addCategoryItemFab;
        private FloatingActionButton addCategoryFab;
        private List<MealMenuItemFlatModel> mealMenuCategories;
        private bool isFabOpen;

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
            this.addCategoryItemFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.meal_request_monitor_menu_add_category_item_fab);
            this.addCategoryFab = this.View.FindViewById<FloatingActionButton>(Resource.Id.meal_request_monitor_menu_add_category_fab);

            if (this.mealMenuItemsRecycler == null || this.progressBar == null || this.SubmitProgressBar == null
                || this.txtMessage == null || this.cancelButton == null || this.submitButton == null ||
                this.addFab == null || this.addCategoryItemFab == null || this.addCategoryFab == null)
                return;

            this.mealMenuItemsRecycler.SetLayoutManager(new LinearLayoutManager(this.Activity, LinearLayoutManager.Vertical, false));
            this.mealMenuItemsRecycler.SetAdapter(null);

            if (this.itemDecoration != null)
                this.mealMenuItemsRecycler.RemoveItemDecoration(this.itemDecoration);

            this.itemDecoration = new MarginItemDecoration((int)Resources.GetDimension(Resource.Dimension.recycler_items_space));
            this.mealMenuItemsRecycler.AddItemDecoration(itemDecoration);

            this.addFab.BackgroundTintList = new Android.Content.Res.ColorStateList(UIHelper.GetStates(), new int[] { UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor(), UIHelper.GetTransparentColor() });

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            //Hide the recycler
            this.mealMenuItemsRecycler.Visibility = ViewStates.Gone;

            //Show the loader
            this.progressBar.Visibility = ViewStates.Visible;
            this.SubmitProgressBar.Visibility = ViewStates.Gone;

            //Hide the textView
            this.txtMessage.Visibility = ViewStates.Gone;

            //Make an Async call to get the model from the server
            Task.Run(async () =>
            {
                Tuple<MealMenu, string> result = await GetMealMenu();
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleMealMenuModel(result.Item1, result.Item2);
                });
            });

            this.isFabOpen = this.Activity.Intent?.GetBooleanExtra("isFabOpen", false) ?? false;
            if (this.isFabOpen)
                ShowFabMenu();
            else
                HideFabMenu();
        }

        private void AddFab_Click(object sender, EventArgs e)
        {
            Add();
        }

        private async void CancelButton_Click(object sender, EventArgs e)
        {
            if (this.ButtonsClickRegulator.GetAndSet(nameof(MealRequestMonitorMenuFragment)))
                return;

            await Cancel();

            this.ButtonsClickRegulator.Reset(nameof(MealRequestMonitorMenuFragment));
        }

        private async void SubmitButton_Click(object sender, EventArgs e)
        {
            if (this.ButtonsClickRegulator.GetAndSet(nameof(MealRequestMonitorMenuFragment)))
                return;

            await SubmitUpdatedMenu();

            this.ButtonsClickRegulator.Reset(nameof(MealRequestMonitorMenuFragment));
        }

        private void Add()
        {
            //https://stackoverflow.com/questions/30699302/android-design-support-library-expandable-floating-action-buttonfab-menu
            if (!isFabOpen)
                ShowFabMenu();
            else
                HideFabMenu();
        }

        private void ShowFabMenu()
        {
            isFabOpen = true;
            this.addCategoryItemFab.Visibility = ViewStates.Visible;
            this.addCategoryItemFab.Animate().TranslationY(-this.Resources.GetDimension(Resource.Dimension.sub_fab_58)); //Fab button size plus 5 top plus 5 bottom => [48 + 5 + 5] = 55

            this.addCategoryFab.Visibility = ViewStates.Visible;
            this.addCategoryFab.Animate().TranslationY(-this.Resources.GetDimension(Resource.Dimension.sub_fab_111)); //Above Fab Button size * 2 minus 5 => [(58 * 2)-5] = 111 
        }

        private void HideFabMenu()
        {
            isFabOpen = false;
            this.addCategoryItemFab.Animate().TranslationY(0).WithEndAction(new Java.Lang.Runnable(() => { addCategoryItemFab.Visibility = ViewStates.Gone; }));
            this.addCategoryFab.Animate().TranslationY(0).WithEndAction(new Java.Lang.Runnable(() => { addCategoryFab.Visibility = ViewStates.Gone; }));
        }

        private async Task Cancel()
        {
            await MainThread.InvokeOnMainThreadAsync(() => {
                InitFlow();
            });            
        }

        public async Task SubmitUpdatedMenu()
        {
            this.SubmitProgressBar.Visibility = ViewStates.Visible;

            await Task.Run(async () => {
                Tuple<bool, string> result = await SubmitMealMenu((this.mealMenuItemsRecycler.GetAdapter() as MealRequestsMonitorMenuAdapter)?.GetModel(), this.mealMenuCategories);
                await MainThread.InvokeOnMainThreadAsync(() => {
                    HandlePostMealMenuModel(result.Item1, result.Item2);
                });
            });            
        }

        public void HandleMealMenuModel(MealMenu menu, string message)
        {
            if (!this.IsAdded)
                return;

            if (menu != null && string.IsNullOrEmpty(message))
            {
                //Add the menu in the cache so that AddMenuCategoryActivity can access it if required
                ServicesProvider.Cache.SetInMemoryCache("MealRequestMonitor_MealMenu", JsonConvert.SerializeObject(menu), TimeSpan.FromDays(365));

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

        private void BindSubscriptions()
        {
            this.ButtonsClickRegulator = new ClickRegulator();

            this.submitButton.Click -= SubmitButton_Click;
            this.submitButton.Click += SubmitButton_Click;

            this.cancelButton.Click -= CancelButton_Click;
            this.cancelButton.Click += CancelButton_Click;

            this.addFab.Click -= AddFab_Click;
            this.addFab.Click += AddFab_Click;

            this.addCategoryItemFab.Click -= AddCategoryItemFab_Click;
            this.addCategoryItemFab.Click += AddCategoryItemFab_Click;

            this.addCategoryFab.Click -= AddCategoryFab_Click;
            this.addCategoryFab.Click += AddCategoryFab_Click;
        }

        private void AddCategoryFab_Click(object sender, EventArgs e)
        {
            Intent addMenuCategoryIntent = new Intent(this.Context, typeof(AddMealMenuCategoryActivity));
            this.Activity.StartActivity(addMenuCategoryIntent);
        }

        private void AddCategoryItemFab_Click(object sender, EventArgs e)
        {
            Intent addMenuItemIntent = new Intent(this.Context, typeof(AddMealMenuItemActivity));
            this.Activity.StartActivity(addMenuItemIntent);
        }

        public void DisposeSubscriptions()
        {
            this.ButtonsClickRegulator?.Dispose();
            this.ButtonsClickRegulator = null;

            this.mealMenuItemsRecycler?.GetAdapter()?.Dispose();
            this.mealMenuItemsRecycler?.SetLayoutManager(null);
            this.mealMenuItemsRecycler?.SetAdapter(null);

            this.submitButton.Click -= SubmitButton_Click;
            this.cancelButton.Click -= CancelButton_Click;
            this.addFab.Click -= AddFab_Click;
            this.addCategoryItemFab.Click -= AddCategoryItemFab_Click;
            this.addCategoryFab.Click -= AddCategoryFab_Click;
        }

        public void HandlePostMealMenuModel(bool success, string message)
        {
            if (!this.IsAdded)
                return;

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

        public override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Activity.Intent?.Extras ?? new Bundle();
            existingExtras.PutBoolean("isFabOpen", this.isFabOpen);
            this.Activity.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private async Task<Tuple<MealMenu, string>> GetMealMenu()
        {
            MealMenu mealMenu = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetMealMenuUrl());
                mealMenu = JsonConvert.DeserializeObject<MealMenu>(resultsresponse.Content.ReadAsStringAsync().Result);
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = this.Activity.GetString(Resource.String.no_internet_error);
                }
                //Any other error
                else
                {
                    message = this.Activity.GetString(Resource.String.general_error);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }
            return new Tuple<MealMenu, string>(mealMenu, message);
        }

        private async Task<Tuple<bool, string>> SubmitMealMenu(List<MealMenuItemFlatModel> menu, List<MealMenuItemFlatModel> categories)
        {
            bool success = false;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverAPIToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverAPIToken);

                string partnerToken = await SecureStorage.GetAsync("PartnerToken");
                httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

                MealMenu mealMenu = new MealMenu
                {
                    MenuCategories = MealMenu.FromMealMenuFlatModel(menu, categories),
                    Version = string.Empty
                };

                string jsonContent = JsonConvert.SerializeObject(mealMenu);
                StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage resultsResponse = await httpClient.PostAsync(Urls.GetPostMealMenuUrl(), content);

                if (resultsResponse.IsSuccessStatusCode)
                {
                    success = true;
                }
                else
                {
                    success = false;
                    throw new Exception();
                }
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = this.Activity.GetString(Resource.String.no_internet_error);
                }
                //Any other error
                else
                {
                    message = this.Activity.GetString(Resource.String.general_error);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<bool, string>(success,message);
        }        
    }
}