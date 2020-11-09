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
using Android.Support.V7.Widget;
using Android.Views;
using Android.Widget;
using Framework.Models;
using Google.Android.Material.Snackbar;
using Google.Android.Material.TextField;
using Hotel.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using Newtonsoft.Json;
using Xamarin.Essentials;
using Encoding = System.Text.Encoding;
using FileProvider = Android.Support.V4.Content.FileProvider;
using Observable = System.Reactive.Linq.Observable;
using Framework.Common;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class AddMenuItemActivity : AbstractActivity
	{
		private IDisposable _clickSubmitObservable;
		private IDisposable _clickTakePhotoObservable;
		private Button _submitButton;
		private ProgressBar _submitProgressBar;
		private SubmitMealMenuItemTask _submitMenuMenuTask;
	    private TextInputEditText _titleEditText;
		private TextInputEditText _shortDescriptionEditText;
		private TextInputEditText _longDescriptionEditText;
		private TextInputEditText _priceEditText;
		private CheckBox _isAvailableCheckbox;
		private Spinner _categoriesSpinner;
		private AppCompatImageView _photoImageView;
		private ImageButton _takePhotoButton;
		private GetMealMenuTask _getMenuTask;
		private MealMenu _mealMenu;
		private static int REQUEST_IMAGE_CAPTURE = 1;
		private string _currentPhotoPath;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_add_menu_item);

			if (this.SupportActionBar != null)
			{
				this.SupportActionBar.SetDisplayHomeAsUpEnabled(true);
				this.SupportActionBar.SetDisplayShowHomeEnabled(true);

				this.SupportActionBar.SetDisplayShowCustomEnabled(true);
				this.SupportActionBar.SetDisplayShowTitleEnabled(false);

				var titleBarView = LayoutInflater.From(this).Inflate(Resource.Layout.activity_title_bar, null);
				this.SupportActionBar.CustomView = titleBarView;
			}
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

			this._titleEditText = FindViewById<TextInputEditText>(Resource.Id.add_menu_item_activity_title_edit_text);
			this._shortDescriptionEditText = FindViewById<TextInputEditText>(Resource.Id.add_menu_item_activity_short_description_edit_text);
			this._longDescriptionEditText = FindViewById<TextInputEditText>(Resource.Id.add_menu_item_activity_long_description_edit_text);

			this._priceEditText = FindViewById<TextInputEditText>(Resource.Id.add_menu_item_activity_price_edit_text);
			this._isAvailableCheckbox = FindViewById<CheckBox>(Resource.Id.add_menu_item_activity_is_available_checkbox);

			this._submitProgressBar = FindViewById<ProgressBar>(Resource.Id.add_menu_item_activity_submit_request_progress);
			this._submitProgressBar.Visibility = ViewStates.Gone;

			this._submitButton = FindViewById<Button>(Resource.Id.add_menu_item_activity_submit_item_button);

			this._photoImageView = FindViewById<AppCompatImageView>(Resource.Id.add_menu_item_activity_photo);

			if (this.SupportActionBar != null)
				this.SupportActionBar.CustomView.FindViewById<TextView>(Resource.Id.activity_title_bar_textview).Text = "Add Menu Item";

			if (string.IsNullOrWhiteSpace(this._currentPhotoPath))
				this._currentPhotoPath = this.Intent.GetStringExtra("CurrentPhotoPath");

			this._takePhotoButton = FindViewById<ImageButton>(Resource.Id.add_menu_item_activity_photo_button);

			_clickSubmitObservable?.Dispose();
			_clickSubmitObservable = Observable.FromEventPattern(
					handler => this._submitButton.Click += handler,
					handler => this._submitButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe(onNext:
					(obj) =>
					{
						SubmitNewMenuItem();
					});

			_clickTakePhotoObservable?.Dispose();
			_clickTakePhotoObservable = Observable.FromEventPattern(
					handler => this._takePhotoButton.Click += handler,
					handler => this._takePhotoButton.Click -= handler)
				.Window(() => Observable.Interval(TimeSpan.FromMilliseconds(Constants.ThrottleMillisecondsSecondsDuration)))
				.SelectMany(x => x.Take(1))
				.Select(x => Observable.FromAsync(async () => { await TakePhoto(); }))
				.Concat()
				.SubscribeOn(TaskPoolScheduler.Default)
				.ObserveOn(SynchronizationContext.Current)
				.Subscribe();

			this._categoriesSpinner = FindViewById<Spinner>(Resource.Id.add_menu_item_activity_categories_spinner);
			if (this._categoriesSpinner.Adapter == null)
				this._categoriesSpinner.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerDropDownItem, new List<string> { "Categories" });

			//Make an Async call to get the model from the server
			if (this._getMenuTask == null || this._getMenuTask.GetStatus() == AsyncTask.Status.Finished)
			{
				this._getMenuTask = new GetMealMenuTask(this);
				this._getMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		private async Task TakePhoto()
		{
			var cameraStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();
			if (cameraStatus != PermissionStatus.Granted)
			{
				cameraStatus = await Permissions.RequestAsync<Permissions.Camera>();
			}

			if (cameraStatus != PermissionStatus.Granted)
				return;

			var storageStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();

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

			Bitmap image = BitmapFactory.DecodeFile(this._currentPhotoPath);
			this._photoImageView.SetImageBitmap(image);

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

			this._currentPhotoPath = image.AbsolutePath;

			return image;
		}

		private void BroadcastNewImageCreation()
		{
			try
			{
				Intent mediaScanIntent = new Intent(Intent.ActionMediaScannerScanFile);
				Java.IO.File file = new Java.IO.File(_currentPhotoPath);
				var contentUri = Android.Net.Uri.FromFile(file);
				mediaScanIntent.SetData(contentUri);
				this.SendBroadcast(mediaScanIntent);
			}
			catch (Exception ex)
			{
				Crashes.TrackError(ex);
			}
		}

		public void HandlePostMealItemMenuModel(bool success, string message)
		{
			this._submitProgressBar.Visibility = ViewStates.Gone;

			if (success && string.IsNullOrEmpty(message))
			{
				this._titleEditText.Text = string.Empty;
				this._shortDescriptionEditText.Text = string.Empty;
				this._longDescriptionEditText.Text = string.Empty;
				this._isAvailableCheckbox.Checked = false;
				this._priceEditText.Text = string.Empty;
				this._photoImageView.SetImageBitmap(null);
				this._categoriesSpinner.SetSelection(0);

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
				this._mealMenu = mealMenu;

				var categories = mealMenu.ToMealMenuItemFlatModels().Where(menuItem => menuItem.IsCategory).OrderBy(category => category.CategoryOrder).Select(category => category.Title).ToList();
				if (this._categoriesSpinner.Adapter is ArrayAdapter arrayAdapter)
				{
					arrayAdapter.Clear();
					arrayAdapter.Add("Categories");
					arrayAdapter.AddAll(categories);
					this._categoriesSpinner.Adapter = arrayAdapter;
				}
				else
				{
					var allCategories = new List<string> { "Categories" };
					allCategories.AddRange(categories);
					var newArrayAdapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerDropDownItem, allCategories);
					this._categoriesSpinner.Adapter = newArrayAdapter;
				}

				var selectedCategory = this.Intent.GetIntExtra("SelectedMealMenuCategory", 0);
				this._categoriesSpinner.SetSelection(selectedCategory);

				if (this._categoriesSpinner.OnItemSelectedListener == null)
					this._categoriesSpinner.OnItemSelectedListener = new SpinnerSelectedListener(this);

			}
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			var existingExtras = this.Intent.Extras ?? new Bundle();
			existingExtras.PutInt("SelectedMealMenuCategory", this._categoriesSpinner.SelectedItemPosition);
			existingExtras.PutInt("CurrentPhotoPath", this._categoriesSpinner.SelectedItemPosition);
			this.Intent.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private void SubmitNewMenuItem()
		{
			if (this._categoriesSpinner.SelectedItemPosition == 0 ||
				string.IsNullOrEmpty(this._titleEditText.Text) ||
				string.IsNullOrEmpty(this._shortDescriptionEditText.Text) ||
				string.IsNullOrEmpty(this._longDescriptionEditText.Text) ||
				string.IsNullOrEmpty(this._priceEditText.Text) ||
				!Regex.Match(this._priceEditText.Text, @"^[0-9]+(\.[0-9]+)?$").Success)
			{
				UIHelper.ShowSnackBar(this, "Please provide valid information for all fields", Snackbar.LengthLong);
				return;
			}

			var newItemModel = new MealMenuItemModel
			{
				Title = this._titleEditText.Text,
				ShortDescription = this._shortDescriptionEditText.Text,
				LongDescription = this._longDescriptionEditText.Text,
				Id = Guid.NewGuid().ToString(),
				Price = this._priceEditText.Text,
				IsAvailable = this._isAvailableCheckbox.Checked,
				CategoryId = this._mealMenu.ToMealMenuItemFlatModels().Where(menuItem => menuItem.IsCategory).OrderBy(category => category.CategoryOrder).ElementAt(this._categoriesSpinner.SelectedItemPosition - 1).Id,
				PhotoPath = this._currentPhotoPath
			};

			this._submitProgressBar.Visibility = ViewStates.Visible;
			this._submitMenuMenuTask = new SubmitMealMenuItemTask(this, newItemModel);
			this._submitMenuMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private void DisposeSubscriptions()
		{
			_clickSubmitObservable?.Dispose();
			_clickTakePhotoObservable?.Dispose();

			if (this._categoriesSpinner.OnItemSelectedListener != null)
				this._categoriesSpinner.OnItemSelectedListener = null;

			this._submitMenuMenuTask?.Cancel(true);
			this._submitMenuMenuTask = null;
			this._getMenuTask?.Cancel(true);
			this._getMenuTask = null;
		}

		protected override void OnResume()
		{
			Init();
			base.OnResume();
		}

		public void SpinnerValueSelected(int position)
		{
			var existingExtras = this.Intent.Extras ?? new Bundle();
			existingExtras.PutInt("SelectedMealMenuCategory", position);
			this.Intent.PutExtras(existingExtras);
		}

		private class SubmitMealMenuItemTask : AsyncTask
		{
			private WeakReference<AddMenuItemActivity> _weakActivity;
			private MealMenuItemModel _mealMenuItemModel;
			private string _message;
			private bool _success;

			public SubmitMealMenuItemTask(AddMenuItemActivity activity, MealMenuItemModel itemModel)
			{
				this._weakActivity = new WeakReference<AddMenuItemActivity>(activity);
				this._mealMenuItemModel = itemModel;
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
						var rotatedSavebitmap = RotateImageIfRequired(saveBitmap, this._mealMenuItemModel.PhotoPath);
						var photoBitmap = rotatedSavebitmap ?? saveBitmap;

						using (var stream = new MemoryStream())
						{
							photoBitmap.Compress(Bitmap.CompressFormat.Jpeg, 100, stream);
							var bytes = stream.ToArray();
							this._mealMenuItemModel.PhotoEncodedString = Convert.ToBase64String(bytes);
						}
					}

					var httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> addTokensToHeader = async () =>
					{
						string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);
					};
					addTokensToHeader().Wait();

					var jsonContent = JsonConvert.SerializeObject(this._mealMenuItemModel);
					var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

					Task<HttpResponseMessage> postModelsTask = httpClient.PostAsync(UIHelper.GetPostMealMenuItemUrl(), content);

					Func<Task> postMealMenuModel = async () =>
					{
						var resultsResponse = await postModelsTask;
						var response = resultsResponse.Content.ReadAsStringAsync().Result;

						if (string.Equals(response, "true", StringComparison.OrdinalIgnoreCase))
						{
							this._success = true;
						}
						else
						{
							this._success = false;
							throw new Exception("False Returned by Server");
						}
					};

					postMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);

					this._weakActivity.TryGetTarget(out var activity);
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
				this._weakActivity.TryGetTarget(out var activity);
				activity?.HandlePostMealItemMenuModel(this._success, this._message);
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
				var httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());
				Task<HttpResponseMessage> getModelsTask = httpClient.GetAsync(UIHelper.GetMealMenuUrl());

				Func<Task> getMealMenuModel = async () =>
				{
					var resultsresponse = await getModelsTask;
					this._mealMenuModel = JsonConvert.DeserializeObject<MealMenu>(resultsresponse.Content.ReadAsStringAsync().Result);
				};

				try
				{
					getMealMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this._weakActivity.TryGetTarget(out var activity);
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
				this._weakActivity.TryGetTarget(out var activity);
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