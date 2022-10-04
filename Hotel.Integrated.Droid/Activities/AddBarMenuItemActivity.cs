using Android;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reactive.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.Media;
using Android.OS;
using Android.Provider;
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
using Hotel.Integrated.Droid.Services;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Activities
{
    [Activity(ParentActivity = typeof(WineRequestsMonitorActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]
    public class AddBarMenuItemActivity : AbstractActivity
    {
        private Button submitButton;
        private ProgressBar submitProgressBar;
        private TextInputEditText titleEditText;
        private TextInputEditText shortDescriptionEditText;
        private TextInputEditText priceEditText;
        private Spinner categoriesSpinner;
        private AppCompatImageView photoImageView;
        private ImageButton takePhotoButton;
        private ImageButton selectFileButton;
        private BarProducts barProducts;
        private static int REQUEST_IMAGE_CAPTURE = 1;
        private string currentPhotoPath;
        private FileResult selectedFileResult;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_add_bar_menu_item);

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
            this.ParentView = FindViewById<RelativeLayout>(Resource.Id.add_bar_menu_item_activity_relative_content);
            this.titleEditText = FindViewById<TextInputEditText>(Resource.Id.add_bar_menu_item_activity_title_edit_text);
            this.shortDescriptionEditText = FindViewById<TextInputEditText>(Resource.Id.add_bar_menu_item_activity_short_description_edit_text);
            this.priceEditText = FindViewById<TextInputEditText>(Resource.Id.add_bar_menu_item_activity_price_edit_text);
            this.submitProgressBar = FindViewById<ProgressBar>(Resource.Id.add_bar_menu_item_activity_submit_request_progress);
            this.submitButton = FindViewById<Button>(Resource.Id.add_bar_menu_item_activity_submit_item_button);
            this.photoImageView = FindViewById<AppCompatImageView>(Resource.Id.add_bar_menu_item_activity_photo);
            this.takePhotoButton = FindViewById<ImageButton>(Resource.Id.add_bar_menu_item_activity_photo_button);
            this.selectFileButton = FindViewById<ImageButton>(Resource.Id.add_bar_menu_item_activity_file_button);
            this.categoriesSpinner = FindViewById<Spinner>(Resource.Id.add_bar_menu_item_activity_categories_spinner);

            if (this.ParentView == null || this.titleEditText == null || this.shortDescriptionEditText == null ||
                this.priceEditText == null || this.submitProgressBar == null ||
                this.submitButton == null ||
                this.photoImageView == null || this.takePhotoButton == null || this.selectFileButton == null ||
                this.categoriesSpinner == null)
                return;

            this.submitProgressBar.Visibility = ViewStates.Gone;

            TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
            if (titleBarTextView != null)
                titleBarTextView.Text = "Add Bar Menu Item";

            BindSubscriptions();
            InitFlow();
        }

        private void InitFlow()
        {
            string barProductsMenu = ServicesProvider.Cache.Get("BarRequestMonitor_BarProductsMenu");
            if (string.IsNullOrEmpty(barProductsMenu))
                Finish();

            this.barProducts = JsonConvert.DeserializeObject<BarProducts>(barProductsMenu);

            if (this.categoriesSpinner.Adapter == null)
                this.categoriesSpinner.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerDropDownItem, new List<string> { "Categories", WineMenuCategory.Whites.ToString(), WineMenuCategory.Reds.ToString(), WineMenuCategory.Cocktails.ToString(), WineMenuCategory.Champagnes.ToString() });

            int? selectedCategory = this.Intent?.GetIntExtra("SelectedBarMenuCategory", 0);
            if (selectedCategory != null)
                this.categoriesSpinner.SetSelection((int)selectedCategory);
        }

        private async void SelectFileButton_Click(object sender, EventArgs e)
        {
            this.currentPhotoPath = null;
            await PickImage();
        }

        private async void TakePhotoButton_Click(object sender, EventArgs e)
        {
            this.selectedFileResult = null;
            await TakePhoto();
        }

        private async void SubmitButton_Click(object sender, EventArgs e)
        {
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
                return;

            PermissionStatus storageStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();

            if (storageStatus != PermissionStatus.Granted)
            {
                storageStatus = await Permissions.RequestAsync<Permissions.StorageWrite>();
            }

            if (storageStatus != PermissionStatus.Granted)
                return;

            Intent takePictureIntent = new Intent(MediaStore.ActionImageCapture);
            if (takePictureIntent.ResolveActivity(this.PackageManager) != null)
            {
                Java.IO.File photoFile = null;

                try
                {
                    photoFile = CreateImageFile();
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }

                if (photoFile != null)
                {
                    Android.Net.Uri photoUri = FileProvider.GetUriForFile(this, "com.realtimemechanics.hotel.droid.fileprovider", photoFile);
                    takePictureIntent.PutExtra(MediaStore.ExtraOutput, photoUri);
                    StartActivityForResult(takePictureIntent, REQUEST_IMAGE_CAPTURE);
                }
            }
        }

        protected override void OnActivityResult(int requestCode, Result resultCode, Intent data)
        {
            if (requestCode == REQUEST_IMAGE_CAPTURE && resultCode == Result.Ok)
            {
                try
                {
                    SetImage();
                }
                catch (Exception ex)
                {
                    Crashes.TrackError(ex);
                }
            }
            base.OnActivityResult(requestCode, resultCode, data);
        }

        private void SetImage()
        {
            //FFImage Loading is not working on the tablet..strange..
            //ImageService.Instance.LoadFile(this.currentPhotoPath)
            //	.DownSample(width: this.PhotoImageView.Width)
            //	.FadeAnimation(true)
            //	.Into(this.PhotoImageView);

            Bitmap image = BitmapFactory.DecodeFile(this.currentPhotoPath);
            Bitmap rotatedBitmap = RotateImageIfRequired(image, this.currentPhotoPath);
            Bitmap photoBitmap = rotatedBitmap ?? image;
            this.photoImageView.SetImageBitmap(photoBitmap);

            BroadcastNewImageCreation();
        }

        private Java.IO.File CreateImageFile()
        {
            string timeStamp = DroidUtils.GetCurrentLocalDateTime().ToString("dd_MM_yyyy_HH_mm_ss");
            string imageFileName = timeStamp + "_";

            Java.IO.File storageDir = GetExternalFilesDir(Android.OS.Environment.DirectoryPictures);
            Java.IO.File image = Java.IO.File.CreateTempFile(
                imageFileName,  /* prefix */
                ".jpg",         /* suffix */
                storageDir      /* directory */
            );

            this.currentPhotoPath = image.AbsolutePath;

            return image;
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
        }

        private void BroadcastNewImageCreation()
        {
            try
            {
                //https://stackoverflow.com/questions/60203353/action-media-scanner-scan-filestring-is-deprecated
                Java.IO.File file = new Java.IO.File(currentPhotoPath);
                MediaScannerConnection.ScanFile(this,
                new String[] { file.ToString() },
                new String[] { file.Name }, null);

                //Intent mediaScanIntent = new Intent(Intent.ActionMediaScannerScanFile);
                //Uri contentUri = Android.Net.Uri.FromFile(file);
                //mediaScanIntent.SetData(contentUri);
                //this.SendBroadcast(mediaScanIntent);
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
            }
        }

        public void HandlePostBarMenuItemModel(bool success, string message)
        {
            if (!UIHelper.IsActivityVisible(this))
                return;

            this.submitProgressBar.Visibility = ViewStates.Gone;

            if (success && string.IsNullOrEmpty(message))
            {
                this.titleEditText.Text = string.Empty;
                this.shortDescriptionEditText.Text = string.Empty;
                this.priceEditText.Text = string.Empty;
                this.photoImageView.SetImageBitmap(null);
                this.categoriesSpinner.SetSelection(0);

                UIHelper.ShowSnackBar(this, "New bar item added! Please contact support for photo set up.", Snackbar.LengthLong);
            }
            else
            {
                UIHelper.ShowSnackBar(this, "Error adding new bar menu item - please try again", Snackbar.LengthLong);
            }
        }

        protected override void OnSaveInstanceState(Bundle outState)
        {
            Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
            existingExtras.PutInt("SelectedBarMenuCategory", this.categoriesSpinner.SelectedItemPosition);
            this.Intent?.PutExtras(existingExtras);
            base.OnSaveInstanceState(outState);
        }

        private async Task SubmitNewMenuItem()
        {
            if (this.categoriesSpinner.SelectedItemPosition == 0 ||
                string.IsNullOrEmpty(this.titleEditText.Text) ||
                string.IsNullOrEmpty(this.shortDescriptionEditText.Text) ||
                string.IsNullOrEmpty(this.priceEditText.Text) ||
                !Regex.Match(this.priceEditText.Text, @"^[0-9]+(\.[0-9]+)?$").Success)
            {
                UIHelper.ShowSnackBar(this, "Please provide valid information for all fields", Snackbar.LengthLong);
                return;
            }

            WineMenuItemModel newItemModel = new WineMenuItemModel
            {
                Title = this.titleEditText.Text,
                ShortDescription = this.shortDescriptionEditText.Text,
                Id = Guid.NewGuid().ToString(),
                Price = this.priceEditText.Text,
                IsAvailable = false,
                CategoryId = this.barProducts.ProductCategories.OrderBy(category => category.Index).ElementAt(this.categoriesSpinner.SelectedItemPosition - 1).Id,
                PhotoPath = this.currentPhotoPath
            };

            this.submitProgressBar.Visibility = ViewStates.Visible;

            await Task.Run(async () =>
            {
                Tuple<bool, string> result = await SubmitBarMenuItem(newItemModel, this.selectedFileResult);
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    HandlePostBarMenuItemModel(result.Item1, result.Item2);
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
            this.submitButton.Click -= SubmitButton_Click;
            this.submitButton.Click += SubmitButton_Click;

            this.takePhotoButton.Click -= TakePhotoButton_Click;
            this.takePhotoButton.Click += TakePhotoButton_Click;

            this.selectFileButton.Click -= SelectFileButton_Click;
            this.selectFileButton.Click += SelectFileButton_Click;

            this.categoriesSpinner.OnItemSelectedListener = new SpinnerSelectedListener(this);
        }

        private void DisposeSubscriptions()
        {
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
            existingExtras.PutInt("SelectedBarMenuCategory", position);
            this.Intent?.PutExtras(existingExtras);
        }

        private class SpinnerSelectedListener : Java.Lang.Object, AdapterView.IOnItemSelectedListener
        {
            private WeakReference<AddBarMenuItemActivity> _weakActivity;

            public SpinnerSelectedListener(AddBarMenuItemActivity activity)
            {
                this._weakActivity = new WeakReference<AddBarMenuItemActivity>(activity);
            }

            public void OnItemSelected(AdapterView parent, View view, int position, long id)
            {
                this._weakActivity.TryGetTarget(out AddBarMenuItemActivity activity);

                activity?.SpinnerValueSelected(position);
            }

            public void OnNothingSelected(AdapterView parent)
            {

            }
        }

        private async Task<Tuple<bool, string>> SubmitBarMenuItem(WineMenuItemModel barMenuItemModel, FileResult selectedFileResult)
        {
            bool success = false;
            string message = null;

            HotelHttpClient httpClient = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(barMenuItemModel.PhotoPath))
                {
                    //Process the image
                    BitmapFactory.Options bmOptions = new BitmapFactory.Options();
                    bmOptions.InJustDecodeBounds = true;

                    BitmapFactory.DecodeFile(barMenuItemModel.PhotoPath, bmOptions);

                    int photoW = bmOptions.OutWidth;
                    int photoH = bmOptions.OutHeight;

                    BitmapFactory.Options savebmOptions = new BitmapFactory.Options();
                    savebmOptions.InSampleSize = CalculateInSampleSize(photoW, photoH, 2400, 1600);
                    savebmOptions.InJustDecodeBounds = false;

                    Bitmap saveBitmap = BitmapFactory.DecodeFile(barMenuItemModel.PhotoPath, savebmOptions);
                    Bitmap rotatedSavebitmap = RotateImageIfRequired(saveBitmap, barMenuItemModel.PhotoPath);
                    Bitmap photoBitmap = rotatedSavebitmap ?? saveBitmap;

                    using (MemoryStream stream = new MemoryStream())
                    {
                        photoBitmap.Compress(Bitmap.CompressFormat.Jpeg, 100, stream);
                        byte[] bytes = stream.ToArray();
                        barMenuItemModel.PhotoEncodedString = Convert.ToBase64String(bytes);
                    }
                }
                else if (selectedFileResult != null)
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
                        barMenuItemModel.PhotoEncodedString = Convert.ToBase64String(bytes);
                    }
                }

                httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

                string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
                httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

                string partnerToken = await SecureStorage.GetAsync("PartnerToken");
                httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

                string jsonContent = JsonConvert.SerializeObject(BarProduct.FromWineMenuItem(barMenuItemModel));
                StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage resultsResponse = await httpClient.PostAsync(Urls.GetPostBarMenuItemUrl(), content); ;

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

        private int CalculateInSampleSize(int rawImageWidth, int rawImageHeight, int reqWidth, int reqHeight)
        {
            // Raw height and width of image
            int height = rawImageHeight;
            int width = rawImageWidth;
            int inSampleSize = 1;

            if (height > reqHeight || width > reqWidth)
            {
                // Calculate ratios of height and width to requested height and width
                float heightRatio = (float)height / (float)reqHeight;
                float widthRatio = (float)width / (float)reqWidth;

                // Choose the largest ratio as inSampleSize value, this will guarantee
                // a final image with both dimensions smaller than or equal to the
                // requested height and width.
                inSampleSize = (int)Math.Ceiling(Math.Max(widthRatio, heightRatio));
            }
            return inSampleSize;
        }

        private Bitmap RotateImageIfRequired(Bitmap bitmap, string photoPath)
        {
            try
            {
                ExifInterface ei = new ExifInterface(photoPath);
                int orientation = ei.GetAttributeInt(ExifInterface.TagOrientation, 0);

                Bitmap rotatedBitmap;
                switch (orientation)
                {

                    case (int)Android.Media.Orientation.Rotate90:
                        rotatedBitmap = RotateImage(bitmap, 90);
                        break;

                    case (int)Android.Media.Orientation.Rotate180:
                        rotatedBitmap = RotateImage(bitmap, 180);
                        break;

                    case (int)Android.Media.Orientation.Rotate270:
                        rotatedBitmap = RotateImage(bitmap, 270);
                        break;
                    default:
                        rotatedBitmap = RotateImage(bitmap, 0);
                        break;
                }
                return rotatedBitmap;
            }
            catch (Exception ex)
            {
                Crashes.TrackError(ex);
                return bitmap;
            }
        }

        private Bitmap RotateImage(Bitmap source, float angle)
        {
            try
            {
                Matrix matrix = new Matrix();
                matrix.PostRotate(angle);
                return Bitmap.CreateBitmap(source, 0, 0, source.Width, source.Height, matrix, true);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}