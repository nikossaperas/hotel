using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Framework.Models;
using Newtonsoft.Json;
using Framework.Helpers;
using Google.Android.Material.Snackbar;
using Hotel.Integrated.Droid.Helpers;
using System.Threading.Tasks;
using Xamarin.Essentials;
using System.Net.Http;
using System;
using Microsoft.AppCenter.Crashes;
using AndroidX.AppCompat.Widget;
using FFImageLoading;
using Framework.Common;
using Android.Graphics;
using System.IO;
using Stream = System.IO.Stream;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(ParentActivity = typeof(AddBreakfastMenuCategoryActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

    public class AddBreakfastMenuCategoryPhotoActivity : AbstractActivity
    {
        private MenuCategoryModel MenuCategoryModel { get; set; }

        private TextView CategoryTitleTextView { get; set; }

        private ImageButton TakePhotoImageButton { get; set; }

        private ImageButton SelectFileImageButton { get; set; }

        private AppCompatImageView CategoryImageView { get; set; }

        private Button SaveImageButton { get; set; }

        private ProgressBar SaveImageProgressBar { get; set; }

        private FileResult selectedFileResult;

        private ClickRegulator AddBreakfastMenuCategoryPhotoClickRegulator;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_add_breakfast_menu_category_photo);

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
            string menuCategoryModel;
            if ((menuCategoryModel = this.Intent?.GetStringExtra("menuCategoryModel")) != null)
            {
                this.MenuCategoryModel = JsonConvert.DeserializeObject<MenuCategoryModel>(menuCategoryModel);
            }
            else
            {
                Finish();
            }

            this.ParentView = FindViewById<RelativeLayout>(Resource.Id.add_breakfast_menu_category_item_photo_activity_relative_content);
            this.CategoryTitleTextView = FindViewById<TextView>(Resource.Id.add_breakfast_menu_category_item_photo_activity_short_description_title_textview);
            this.TakePhotoImageButton = FindViewById<ImageButton>(Resource.Id.add_breakfast_menu_category_item_photo_activity_photo_button);
            this.SelectFileImageButton = FindViewById<ImageButton>(Resource.Id.add_breakfast_menu_category_item_photo_activity_file_button);
            this.CategoryImageView = FindViewById<AppCompatImageView>(Resource.Id.add_breakfast_menu_category_item_photo_activity_photo);
            this.SaveImageButton = FindViewById<Button>(Resource.Id.add_breakfast_menu_category_item_photo_activity_submit_item_button);
            this.SaveImageProgressBar = FindViewById<ProgressBar>(Resource.Id.add_breakfast_menu_category_item_photo_activity_submit_request_progress);

            if (this.ParentView == null || this.CategoryTitleTextView == null ||
                this.TakePhotoImageButton == null || this.SelectFileImageButton == null ||
                this.CategoryImageView == null || this.SaveImageButton == null || this.SaveImageProgressBar == null)
                return;

            this.CategoryTitleTextView.Text = this.MenuCategoryModel.Name;

            TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
            if (titleBarTextView != null)
                titleBarTextView.Text = "Breakfast Category Photo";

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            this.CategoryImageView.SetImageBitmap(null);

            Task.Run(async () =>
            {

                string imageName = Utils.GetImageFileNameFromTitle(this.MenuCategoryModel.Name);

                var imagePixelsHeight = DroidUtils.GetPixelsFromDP(this, 200);
                var imagePixelsWidth = 0;

                var drawable = await ImageService.Instance
                     .LoadUrl(Urls.GetBreakfastImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
                     .DownSample(imagePixelsWidth, imagePixelsHeight)
                     .Retry(Constants.ImageRetryAttempts)
                     .AsBitmapDrawableAsync();

                if (drawable != null)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        this.CategoryImageView.SetImageDrawable(drawable);
                    });
                }
            });
        }

        protected override void OnStop()
        {
            DisposeSubscriptions();
            base.OnStop();
        }

        private void BindSubscriptions()
        {
            this.AddBreakfastMenuCategoryPhotoClickRegulator = new ClickRegulator();

            this.TakePhotoImageButton.Click += TakePhotoImageButton_Click;
            this.SelectFileImageButton.Click += SelectFileImageButton_Click;
            this.SaveImageButton.Click += SaveImageButton_Click;
        }

        private async void SaveImageButton_Click(object sender, EventArgs e)
        {
            if (this.AddBreakfastMenuCategoryPhotoClickRegulator.GetAndSet(nameof(AddBreakfastMenuCategoryPhotoActivity)))
                return;

            await SubmitCategoryPhoto();
        }

        private async Task SubmitCategoryPhoto()
        {
            this.SaveImageProgressBar.Visibility = ViewStates.Visible;

            await Task.Run(async () => {
                Tuple<bool, string> result = await SubmitBreakfastCategoryPhoto(this.MenuCategoryModel.Name, this.selectedFileResult);
                await MainThread.InvokeOnMainThreadAsync(() => {
                    HandlePostBreakfastCategoryPhoto(result.Item1,result.Item2);
                });
            });
        }

        private async void SelectFileImageButton_Click(object sender, EventArgs e)
        {
            if (this.AddBreakfastMenuCategoryPhotoClickRegulator.GetAndSet(nameof(AddBreakfastMenuCategoryPhotoActivity)))
                return;

            this.selectedFileResult = null;
            await PickImage();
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
                            this.CategoryImageView.SetImageBitmap(bitmap);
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
                this.AddBreakfastMenuCategoryPhotoClickRegulator?.Reset(nameof(AddBreakfastMenuCategoryPhotoActivity));
            }
        }

        private async void TakePhotoImageButton_Click(object sender, EventArgs e)
        {
            if (this.AddBreakfastMenuCategoryPhotoClickRegulator.GetAndSet(nameof(AddBreakfastMenuCategoryPhotoActivity)))
                return;

            this.selectedFileResult = null;
            await TakePhoto();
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
                this.AddBreakfastMenuCategoryPhotoClickRegulator.Reset(nameof(AddBreakfastMenuCategoryPhotoActivity));
                return;
            }

            PermissionStatus storageStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();
            if (storageStatus != PermissionStatus.Granted)
            {
                storageStatus = await Permissions.RequestAsync<Permissions.StorageWrite>();
            }

            if (storageStatus != PermissionStatus.Granted)
            {
                this.AddBreakfastMenuCategoryPhotoClickRegulator.Reset(nameof(AddBreakfastMenuCategoryPhotoActivity));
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
                            this.CategoryImageView.SetImageBitmap(bitmap);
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
                this.AddBreakfastMenuCategoryPhotoClickRegulator?.Reset(nameof(AddBreakfastMenuCategoryPhotoActivity));
            }
        }

        public void HandlePostBreakfastCategoryPhoto(bool success, string message)
        {
            this.AddBreakfastMenuCategoryPhotoClickRegulator.Reset(nameof(AddBreakfastMenuCategoryPhotoActivity));

            this.SaveImageProgressBar.Visibility = ViewStates.Gone;

            if (success && string.IsNullOrEmpty(message))
            {
                this.CategoryImageView.SetImageBitmap(null);
                UIHelper.ShowSnackBar(this, "New Category Photo added!", Snackbar.LengthLong);
            }
            else
            {
                UIHelper.ShowSnackBar(this, "Error adding new Category Photo - please try again", Snackbar.LengthLong);
            }
        }

        private void DisposeSubscriptions()
        {
            this.AddBreakfastMenuCategoryPhotoClickRegulator?.Dispose();
            this.AddBreakfastMenuCategoryPhotoClickRegulator = null;

            this.TakePhotoImageButton.Click -= TakePhotoImageButton_Click;
            this.SelectFileImageButton.Click -= SelectFileImageButton_Click;
            this.SaveImageButton.Click -= SaveImageButton_Click;
        }

        protected override void OnResume()
        {
            Init();
            base.OnResume();
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            existingExtras.PutString("menuCategoryModel", JsonConvert.SerializeObject(this.MenuCategoryModel));
            this.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private async Task<Tuple<bool, string>> SubmitBreakfastCategoryPhoto(string categoryName, FileResult selectedFileResult)
        {
            bool success = false;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                string photoEncodedString = null;
                byte[] bytes = null;

                Stream stream = await selectedFileResult.OpenReadAsync();

                using (MemoryStream ms = new MemoryStream())
                {
                    await stream.CopyToAsync(ms);
                    bytes = ms.ToArray();
                }

                if (bytes != null)
                {
                    photoEncodedString = Convert.ToBase64String(bytes);
                }

                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                string partnerToken = await SecureStorage.GetAsync("PartnerToken");
                httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

                string jsonContent = JsonConvert.SerializeObject(new BreakfastMenuCategoryModel { PhotoEncodedString = photoEncodedString, Name = categoryName });
                StringContent content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

                HttpResponseMessage resultsResponse = await httpClient.PostAsync(Urls.GetPostBreakfastCategoryPhotoUrl(), content); ;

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
    }
}