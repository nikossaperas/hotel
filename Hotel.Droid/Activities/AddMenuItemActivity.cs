using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Text.RegularExpressions;
using System.Threading;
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
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using Xamarin.Essentials;
using Encoding = System.Text.Encoding;
using Observable = System.Reactive.Linq.Observable;
using Framework.Common;
using Framework.Helpers;
using Exception = System.Exception;
using Stream = System.IO.Stream;
using Uri = Android.Net.Uri;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class AddMenuItemActivity : AbstractActivity
	{
		private IDisposable clickSubmitObservable;
		private IDisposable clickTakePhotoObservable;
		private IDisposable clickSelectFileObservable;
		private Button submitButton;
		private ProgressBar submitProgressBar;
		private SubmitMealMenuItemTask submitMenuMenuTask;
		private TextInputEditText titleEditText;
		private TextInputEditText shortDescriptionEditText;
		private TextInputEditText longDescriptionEditText;
		private TextInputEditText priceEditText;
		private CheckBox isAvailableCheckbox;
		private Spinner categoriesSpinner;
		private AppCompatImageView photoImageView;
		private ImageButton takePhotoButton;
		private ImageButton selectFileButton;
		private GetMealMenuTask getMenuTask;
		private MealMenu mealMenu;
		private static int REQUEST_IMAGE_CAPTURE = 1;
		private string currentPhotoPath;
		private FileResult selectedFileResult;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_add_menu_item);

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

		public override bool OnOptionsItemSelected(IMenuItem item)
		{
			if (item.ItemId == Android.Resource.Id.Home)
			{
				OnBackPressed();
				return true;
			}
			else
			{
				return base.OnOptionsItemSelected(item);
			}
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
				titleBarTextView.Text = "Add Menu Item";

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
						SubmitNewMenuItem();
					});

			clickTakePhotoObservable?.Dispose();
			clickTakePhotoObservable = Observable.FromEventPattern(
					handler => this.takePhotoButton.Click += handler,
					handler => this.takePhotoButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.Select(x => Observable.FromAsync(async () =>
				{
					this.selectedFileResult = null;
					await TakePhoto();

				}))
				.Concat()
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe();

			clickSelectFileObservable?.Dispose();
			clickSelectFileObservable = Observable.FromEventPattern(
					handler => this.selectFileButton.Click += handler,
					handler => this.selectFileButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.Select(x => Observable.FromAsync(async () =>
				{
					this.currentPhotoPath = null;
					await PickImage();

				}))
				.Concat()
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe();


			if (this.categoriesSpinner.Adapter == null)
				this.categoriesSpinner.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerDropDownItem, new List<string> { "Categories" });

			//Make an Async call to get the model from the server
			if (this.getMenuTask == null || this.getMenuTask.GetStatus() == AsyncTask.Status.Finished)
			{
				this.getMenuTask = new GetMealMenuTask(this);
				this.getMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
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
			this.photoImageView.SetImageBitmap(image);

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

		public void HandlePostMealItemMenuModel(bool success, string message)
		{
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

				UIHelper.ShowSnackBar(this, "New menu item added!", Snackbar.LengthLong);
			}
			else
			{
				UIHelper.ShowSnackBar(this, "Error adding new menu item - please try again later", Snackbar.LengthLong);
			}
		}

		public void HandleMealMenu(MealMenu mealMenu, string message)
		{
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

		private void SubmitNewMenuItem()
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
				PhotoPath = this.currentPhotoPath
			};

			this.submitProgressBar.Visibility = ViewStates.Visible;
			this.submitMenuMenuTask = new SubmitMealMenuItemTask(this, newItemModel, this.selectedFileResult);
			this.submitMenuMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private void DisposeSubscriptions()
		{
			clickSubmitObservable?.Dispose();
			clickTakePhotoObservable?.Dispose();
			clickSelectFileObservable?.Dispose();

			this.photoImageView?.SetImageBitmap(null);

			this.categoriesSpinner.OnItemSelectedListener = null;

			this.submitMenuMenuTask?.Cancel(true);
			this.submitMenuMenuTask = null;
			this.getMenuTask?.Cancel(true);
			this.getMenuTask = null;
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

		private class SubmitMealMenuItemTask : AsyncTask
		{
			private WeakReference<AddMenuItemActivity> _weakActivity;
			private MealMenuItemModel _mealMenuItemModel;
			private FileResult _selectedFileResult;
			private string message;
			private bool success;

			public SubmitMealMenuItemTask(AddMenuItemActivity activity, MealMenuItemModel itemModel, FileResult selectedFileResult)
			{
				this._weakActivity = new WeakReference<AddMenuItemActivity>(activity);
				this._mealMenuItemModel = itemModel;
				this._selectedFileResult = selectedFileResult;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				try
				{
					if (!string.IsNullOrWhiteSpace(this._mealMenuItemModel.PhotoPath))
					{
						//Process the image
						BitmapFactory.Options bmOptions = new BitmapFactory.Options();
						bmOptions.InJustDecodeBounds = true;

						BitmapFactory.DecodeFile(this._mealMenuItemModel.PhotoPath, bmOptions);

						int photoW = bmOptions.OutWidth;
						int photoH = bmOptions.OutHeight;

						BitmapFactory.Options savebmOptions = new BitmapFactory.Options();
						savebmOptions.InSampleSize = CalculateInSampleSize(photoW, photoH, 2400, 1600);
						savebmOptions.InJustDecodeBounds = false;

						Bitmap saveBitmap = BitmapFactory.DecodeFile(this._mealMenuItemModel.PhotoPath, savebmOptions);
						Bitmap rotatedSavebitmap = RotateImageIfRequired(saveBitmap, this._mealMenuItemModel.PhotoPath);
						Bitmap photoBitmap = rotatedSavebitmap ?? saveBitmap;

						using (MemoryStream stream = new MemoryStream())
						{
							photoBitmap.Compress(Bitmap.CompressFormat.Jpeg, 100, stream);
							byte[] bytes = stream.ToArray();
							this._mealMenuItemModel.PhotoEncodedString = Convert.ToBase64String(bytes);
						}
					}
					else if (this._selectedFileResult != null)
					{
						byte[] bytes = null;
						Func<Task> loadImage = async () =>
						{
							Stream stream = await this._selectedFileResult.OpenReadAsync();

							using (MemoryStream ms = new MemoryStream())
							{
								await stream.CopyToAsync(ms);
								bytes = ms.ToArray();
							}
						};

						loadImage().Wait();

						if (bytes != null)
						{
							this._mealMenuItemModel.PhotoEncodedString = Convert.ToBase64String(bytes);
						}
					}

					HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> addTokensToHeader = async () =>
					{
						string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

						string partnerToken = await SecureStorage.GetAsync("PartnerToken");
						httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);
					};
					addTokensToHeader().Wait();

					string jsonContent = JsonConvert.SerializeObject(this._mealMenuItemModel);
					StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

					Task<HttpResponseMessage> postModelsTask = httpClient.PostAsync(Urls.GetPostMealMenuItemUrl(), content);

					Func<Task> postMealMenuModel = async () =>
					{
						HttpResponseMessage resultsResponse = await postModelsTask;
						string response = resultsResponse.Content.ReadAsStringAsync().Result;

						if (string.Equals(response, "true", StringComparison.OrdinalIgnoreCase))
						{
							this.success = true;
						}
						else
						{
							this.success = false;
							throw new Exception("False Returned by Server");
						}
					};

					postMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);

					this._weakActivity.TryGetTarget(out AddMenuItemActivity activity);
					if (activity != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this.message = activity.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this.message = activity.GetString(Resource.String.general_error);
						}
					}
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this._weakActivity.TryGetTarget(out AddMenuItemActivity activity);
				activity?.HandlePostMealItemMenuModel(this.success, this.message);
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
		}

		private class GetMealMenuTask : AsyncTask
		{
			private WeakReference<AddMenuItemActivity> _weakActivity;
			private MealMenu _mealMenuModel;
			private string _message;

			public GetMealMenuTask(AddMenuItemActivity activity)
			{
				this._weakActivity = new WeakReference<AddMenuItemActivity>(activity);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
				Task<HttpResponseMessage> getModelsTask = httpClient.GetAsync(Urls.GetMealMenuUrl());

				Func<Task> getMealMenuModel = async () =>
				{
					HttpResponseMessage resultsresponse = await getModelsTask;
					this._mealMenuModel = JsonConvert.DeserializeObject<MealMenu>(resultsresponse.Content.ReadAsStringAsync().Result);
				};

				try
				{
					getMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this._weakActivity.TryGetTarget(out AddMenuItemActivity activity);
					if (activity != null)
					{
						//No internet connection
						if (ex.InnerException is Java.Net.UnknownHostException)
						{
							this._message = activity.GetString(Resource.String.no_internet_error);
						}
						//Any other error
						else
						{
							this._message = activity.GetString(Resource.String.general_error);
						}
					}
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this._weakActivity.TryGetTarget(out AddMenuItemActivity activity);
				activity?.HandleMealMenu(this._mealMenuModel, this._message);
			}
		}

		private class SpinnerSelectedListener : Java.Lang.Object, AdapterView.IOnItemSelectedListener
		{
			private WeakReference<AddMenuItemActivity> _weakActivity;

			public SpinnerSelectedListener(AddMenuItemActivity activity)
			{
				this._weakActivity = new WeakReference<AddMenuItemActivity>(activity);
			}

			public void OnItemSelected(AdapterView parent, View view, int position, long id)
			{
				this._weakActivity.TryGetTarget(out AddMenuItemActivity activity);

				activity?.SpinnerValueSelected(position);
			}

			public void OnNothingSelected(AdapterView parent)
			{

			}
		}
	}
}