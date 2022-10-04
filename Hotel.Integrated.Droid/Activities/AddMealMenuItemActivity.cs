using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reactive.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Android.App;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Android.Widget;
using AndroidX.AppCompat.Widget;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Google.Android.Material.TextField;
using Hotel.Integrated.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using Xamarin.Essentials;
using Framework.Helpers;
using Encoding = System.Text.Encoding;
using Exception = System.Exception;
using Stream = System.IO.Stream;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(ParentActivity = typeof(MealRequestsMonitorActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

    public class AddMealMenuItemActivity : AbstractActivity
    {
        private Button submitButton;
        private ProgressBar submitProgressBar;
        private TextInputEditText titleEditText;
        private TextInputEditText shortDescriptionEditText;
        private TextInputEditText longDescriptionEditText;
        private TextInputEditText priceEditText;
        private CheckBox isAvailableCheckbox;
        private Spinner categoriesSpinner;
        private AppCompatImageView photoImageView;
        private ImageButton takePhotoButton;
        private ImageButton selectFileButton;      
        private MealMenu mealMenu;
        private FileResult selectedFileResult;
        private ClickRegulator AddMealMenuItemClickRegulator;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_add_meal_menu_item);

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
            this.ParentView = FindViewById<RelativeLayout>(Resource.Id.add_menu_item_activity_relative_content);
            this.titleEditText = FindViewById<TextInputEditText>(Resource.Id.add_menu_item_activity_title_edit_text);
            this.shortDescriptionEditText = FindViewById<TextInputEditText>(Resource.Id.add_menu_item_activity_short_description_edit_text);
            this.longDescriptionEditText = FindViewById<TextInputEditText>(Resource.Id.add_menu_item_activity_long_description_edit_text);
            this.priceEditText = FindViewById<TextInputEditText>(Resource.Id.add_menu_item_activity_price_edit_text);
            this.isAvailableCheckbox = FindViewById<CheckBox>(Resource.Id.add_menu_item_activity_is_available_checkbox);
            this.submitProgressBar = FindViewById<ProgressBar>(Resource.Id.add_menu_item_activity_submit_request_progress);
            this.submitButton = FindViewById<Button>(Resource.Id.add_menu_item_activity_submit_item_button);
            this.photoImageView = FindViewById<AppCompatImageView>(Resource.Id.add_menu_item_activity_photo);
            this.takePhotoButton = FindViewById<ImageButton>(Resource.Id.add_menu_item_activity_photo_button);
            this.selectFileButton = FindViewById<ImageButton>(Resource.Id.add_menu_item_activity_file_button);
            this.categoriesSpinner = FindViewById<Spinner>(Resource.Id.add_menu_item_activity_categories_spinner);

            if (this.ParentView == null || this.titleEditText == null || this.shortDescriptionEditText == null ||
                this.longDescriptionEditText == null ||
                this.priceEditText == null || this.isAvailableCheckbox == null || this.submitProgressBar == null ||
                this.submitButton == null ||
                this.photoImageView == null || this.takePhotoButton == null || this.selectFileButton == null ||
                this.categoriesSpinner == null)
                return;

            this.submitProgressBar.Visibility = ViewStates.Gone;

            TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
            if (titleBarTextView != null)
                titleBarTextView.Text = "Add Meal Menu Item";

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            if (this.categoriesSpinner.Adapter == null)
                this.categoriesSpinner.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerDropDownItem, new List<string> { "Categories" });

            //Make an Async call to get the model from the server
            Task.Run(async () =>
            {
                Tuple<MealMenu, string> result = await GetMealMenu();
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandleMealMenu(result.Item1, result.Item2);
                });
            });
        }

        private async void SelectFileButton_Click(object sender, EventArgs e)
        {
            if (this.AddMealMenuItemClickRegulator.GetAndSet(nameof(AddMealMenuItemActivity)))
                return;

            this.selectedFileResult = null;
            await PickImage();
        }

        private async void TakePhotoButton_Click(object sender, EventArgs e)
        {
            if (this.AddMealMenuItemClickRegulator.GetAndSet(nameof(AddMealMenuItemActivity)))
                return;

            this.selectedFileResult = null;
            await TakePhoto();
        }

        private async void SubmitButton_Click(object sender, EventArgs e)
        {
            if (this.AddMealMenuItemClickRegulator.GetAndSet(nameof(AddMealMenuItemActivity)))
                return;

            await SubmitNewMenuItem();
        }

        private async Task TakePhoto()
        {
            PermissionStatus cameraStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
            if (cameraStatus != PermissionStatus.Granted)
            {
                cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();
            }

            if (cameraStatus != PermissionStatus.Granted)
            {
                this.AddMealMenuItemClickRegulator.Reset(nameof(AddMealMenuItemActivity));
                return;
            }

            PermissionStatus storageStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();

            if (storageStatus != PermissionStatus.Granted)
            {
                storageStatus = await Permissions.RequestAsync<Permissions.StorageWrite>();
            }

            if (storageStatus != PermissionStatus.Granted)
            {
                this.AddMealMenuItemClickRegulator.Reset(nameof(AddMealMenuItemActivity));
                return;
            }

            this.selectedFileResult = await MediaPicker.CapturePhotoAsync();

            try
            {
                if (this.selectedFileResult != null)
                {
                    Bitmap bitmap = null;
                    await Task.Run(async () =>
                    {
                        Stream stream = await this.selectedFileResult.OpenReadAsync();
                        byte[] byteArrayImage = null;
                        using (MemoryStream ms = new MemoryStream())
                        {
                            await stream.CopyToAsync(ms);
                            byteArrayImage = ms.ToArray();
                        }
                        bitmap = await BitmapFactory.DecodeByteArrayAsync(byteArrayImage, 0, byteArrayImage.Length);
                    });

                    if (bitmap != null)
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            this.photoImageView.SetImageBitmap(bitmap);
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                this.AddMealMenuItemClickRegulator.Reset(nameof(AddMealMenuItemActivity));
            }
        }

        private async Task PickImage()
        {
            try
            {
                this.selectedFileResult = await FilePicker.PickAsync(new PickOptions { FileTypes = FilePickerFileType.Images });

                if (this.selectedFileResult != null)
                {
                    Bitmap bitmap = null;
                    await Task.Run(async () =>
                    {
                        Stream stream = await this.selectedFileResult.OpenReadAsync();
                        byte[] byteArrayImage = null;
                        using (MemoryStream ms = new MemoryStream())
                        {
                            await stream.CopyToAsync(ms);
                            byteArrayImage = ms.ToArray();
                        }
                        bitmap = await BitmapFactory.DecodeByteArrayAsync(byteArrayImage, 0, byteArrayImage.Length);
                    });

                    if (bitmap != null)
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            this.photoImageView.SetImageBitmap(bitmap);
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
            finally
            {
                this.AddMealMenuItemClickRegulator.Reset(nameof(AddMealMenuItemActivity));
            }
        }

        public void HandlePostMealItemMenuModel(bool success, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            this.submitProgressBar.Visibility = ViewStates.Gone;

            if (success && string.IsNullOrEmpty(message))
            {
                this.titleEditText.Text = string.Empty;
                this.shortDescriptionEditText.Text = string.Empty;
                this.longDescriptionEditText.Text = string.Empty;
                this.isAvailableCheckbox.Checked = false;
                this.priceEditText.Text = string.Empty;
                this.photoImageView.SetImageBitmap(null);
                this.categoriesSpinner.SetSelection(0);

                UIHelper.ShowSnackBar(this, "New meal menu item added!", Snackbar.LengthLong);
            }
            else
            {
                UIHelper.ShowSnackBar(this, "Error adding new meal menu item - please try again", Snackbar.LengthLong);
            }
        }

        public void HandleMealMenu(MealMenu mealMenu, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            if (mealMenu == null || !string.IsNullOrEmpty(message))
            {
                UIHelper.ShowSnackBar(this, !string.IsNullOrEmpty(message) ? message : this.GetString(Resource.String.general_error), Snackbar.LengthLong);
            }
            else
            {
                this.mealMenu = mealMenu;

                List<string> categories = mealMenu.ToMealMenuItemFlatModels().Where(menuItem => menuItem.IsCategory).OrderBy(category => category.CategoryOrder).Select(category => category.Title).ToList();
                if (this.categoriesSpinner.Adapter is ArrayAdapter arrayAdapter)
                {
                    arrayAdapter.Clear();
                    arrayAdapter.Add("Categories");
                    arrayAdapter.AddAll(categories);
                    this.categoriesSpinner.Adapter = arrayAdapter;
                }
                else
                {
                    List<string> allCategories = new List<string> { "Categories" };
                    allCategories.AddRange(categories);
                    ArrayAdapter newArrayAdapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerDropDownItem, allCategories);
                    this.categoriesSpinner.Adapter = newArrayAdapter;
                }

                int? selectedCategory = this.Intent?.GetIntExtra("SelectedMealMenuCategory", 0);
                if (selectedCategory != null)
                    this.categoriesSpinner.SetSelection((int)selectedCategory);

                if (this.categoriesSpinner.OnItemSelectedListener == null)
                    this.categoriesSpinner.OnItemSelectedListener = new SpinnerSelectedListener(this);
            }
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            existingExtras.PutInt("SelectedMealMenuCategory", this.categoriesSpinner.SelectedItemPosition);
            this.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private async Task SubmitNewMenuItem()
        {
            if (this.categoriesSpinner.SelectedItemPosition == 0 ||
                string.IsNullOrEmpty(this.titleEditText.Text) ||
                string.IsNullOrEmpty(this.shortDescriptionEditText.Text) ||
                string.IsNullOrEmpty(this.longDescriptionEditText.Text) ||
                string.IsNullOrEmpty(this.priceEditText.Text) ||
                !Regex.Match(this.priceEditText.Text, @"^[0-9]+(\.[0-9]+)?$").Success)
            {
                UIHelper.ShowSnackBar(this, "Please provide valid information for all fields", Snackbar.LengthLong);
                return;
            }

            MealMenuItemModel newItemModel = new MealMenuItemModel
            {
                Title = this.titleEditText.Text,
                ShortDescription = this.shortDescriptionEditText.Text,
                LongDescription = this.longDescriptionEditText.Text,
                Id = Guid.NewGuid().ToString(),
                Price = this.priceEditText.Text,
                IsAvailable = this.isAvailableCheckbox.Checked,
                CategoryId = this.mealMenu.ToMealMenuItemFlatModels().Where(menuItem => menuItem.IsCategory).OrderBy(category => category.CategoryOrder).ElementAt(this.categoriesSpinner.SelectedItemPosition - 1).Id,
            };

            this.submitProgressBar.Visibility = ViewStates.Visible;

            await Task.Run(async () =>
            {
                Tuple<bool, string> result = await SubmitMealMenuItem(newItemModel, this.selectedFileResult);
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandlePostMealItemMenuModel(result.Item1, result.Item2);
                });
            });
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        private void BindSubscriptions()
        {
            this.AddMealMenuItemClickRegulator = new ClickRegulator();

            this.submitButton.Click -= SubmitButton_Click;
            this.submitButton.Click += SubmitButton_Click;

            this.takePhotoButton.Click -= TakePhotoButton_Click;
            this.takePhotoButton.Click += TakePhotoButton_Click;

            this.selectFileButton.Click -= SelectFileButton_Click;
            this.selectFileButton.Click += SelectFileButton_Click;
        }

        private void DisposeSubscriptions()
        {
            this.AddMealMenuItemClickRegulator?.Dispose();
            this.AddMealMenuItemClickRegulator = null;

            this.submitButton.Click -= SubmitButton_Click;
            this.takePhotoButton.Click -= TakePhotoButton_Click;
            this.selectFileButton.Click -= SelectFileButton_Click;

            this.photoImageView?.SetImageBitmap(null);

            this.categoriesSpinner.OnItemSelectedListener = null;           
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        public void SpinnerValueSelected(int position)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            existingExtras.PutInt("SelectedMealMenuCategory", position);
            this.Intent?.PutExtras(existingExtras);
        }

        private async Task<Tuple<bool, string>> SubmitMealMenuItem(MealMenuItemModel mealMenuItemModel, FileResult selectedFileResult)
        {
            bool success = false;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                byte[] bytes = null;

                Stream stream = await selectedFileResult.OpenReadAsync();

                using (MemoryStream ms = new MemoryStream())
                {
                    await stream.CopyToAsync(ms);
                    bytes = ms.ToArray();
                }

                if (bytes != null)
                {
                    mealMenuItemModel.PhotoEncodedString = Convert.ToBase64String(bytes);
                }

                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                string partnerToken = await SecureStorage.GetAsync("PartnerToken");
                httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

                string jsonContent = JsonConvert.SerializeObject(mealMenuItemModel);
                StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage resultsResponse = await httpClient.PostAsync(Urls.GetPostMealMenuItemUrl(), content); ;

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
                Crashes.TrackError(ex);
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = this.GetString(Resource.String.no_internet_error);
                }
                //Any other error
                else
                {
                    message = this.GetString(Resource.String.general_error);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<bool, string>(success, message);
        }

        private async Task<Tuple<MealMenu, string>> GetMealMenu()
        {
            MealMenu mealMenuModel = null;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetMealMenuUrl());
                mealMenuModel = JsonConvert.DeserializeObject<MealMenu>(resultsresponse.Content.ReadAsStringAsync().Result);
            }
            catch (Exception ex)
            {
                //No internet connection
                if (ex.InnerException is Java.Net.UnknownHostException)
                {
                    message = this.GetString(Resource.String.no_internet_error);
                }
                //Any other error
                else
                {
                    message = this.GetString(Resource.String.general_error);
                }
            }
            finally
            {
                httpClient?.Dispose();
            }

            return new Tuple<MealMenu, string>(mealMenuModel,message);
        }      

        private class SpinnerSelectedListener : Java.Lang.Object, AdapterView.IOnItemSelectedListener
        {
            private WeakReference<AddMealMenuItemActivity> _weakActivity;

            public SpinnerSelectedListener(AddMealMenuItemActivity activity)
            {
                this._weakActivity = new WeakReference<AddMealMenuItemActivity>(activity);
            }

            public void OnItemSelected(AdapterView parent, View view, int position, long id)
            {
                this._weakActivity.TryGetTarget(out AddMealMenuItemActivity activity);

                activity?.SpinnerValueSelected(position);
            }

            public void OnNothingSelected(AdapterView parent)
            {

            }
        }
    }
}