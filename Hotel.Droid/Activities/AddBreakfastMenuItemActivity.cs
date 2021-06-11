using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reactive.Linq;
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
using Framework.Helpers;
using Encoding = System.Text.Encoding;
using Exception = System.Exception;
using Stream = System.IO.Stream;

namespace Hotel.Droid.Activities
{
	[Activity(ParentActivity = typeof(MainActivity), WindowSoftInputMode = SoftInput.StateHidden | SoftInput.AdjustResize, LaunchMode = LaunchMode.SingleTop, Theme = "@style/AppTheme", ScreenOrientation = ScreenOrientation.Portrait)]

	public class AddBreakfastMenuItemActivity : AbstractActivity
	{
		private Button submitButton;
		private ProgressBar submitProgressBar;
		private SubmitBreakfastMenuItemTask submitMenuMenuTask;
		private TextInputEditText titleEditText;
		private TextInputEditText shortDescriptionEditText;
		private CheckBox isAvailableCheckbox;
		private Spinner categoriesSpinner;
		private AppCompatImageView photoImageView;
		private ImageButton takePhotoButton;
		private ImageButton selectFileButton;
		private GetBreakfastMenuTask getMenuTask;
		private BreakfastMenu BreakfastMenu;
		private static int REQUEST_IMAGE_CAPTURE = 1;
		private string currentPhotoPath;
		private FileResult selectedFileResult;
		private ClickRegulator AddBreakfastMenuItemClickRegulator;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
			SetContentView(Resource.Layout.activity_add_breakfast_menu_item);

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
			this.ParentView = FindViewById<RelativeLayout>(Resource.Id.add_breakfast_menu_item_activity_relative_content);
			this.titleEditText = FindViewById<TextInputEditText>(Resource.Id.add_breakfast_menu_item_activity_title_edit_text);
			this.shortDescriptionEditText = FindViewById<TextInputEditText>(Resource.Id.add_breakfast_menu_item_activity_short_description_edit_text);
			this.isAvailableCheckbox = FindViewById<CheckBox>(Resource.Id.add_breakfast_menu_item_activity_is_available_checkbox);
			this.submitProgressBar = FindViewById<ProgressBar>(Resource.Id.add_breakfast_menu_item_activity_submit_request_progress);
			this.submitButton = FindViewById<Button>(Resource.Id.add_breakfast_menu_item_activity_submit_item_button);
			this.photoImageView = FindViewById<AppCompatImageView>(Resource.Id.add_breakfast_menu_item_activity_photo);
			this.takePhotoButton = FindViewById<ImageButton>(Resource.Id.add_breakfast_menu_item_activity_photo_button);
			this.selectFileButton = FindViewById<ImageButton>(Resource.Id.add_breakfast_menu_item_activity_file_button);
			this.categoriesSpinner = FindViewById<Spinner>(Resource.Id.add_breakfast_menu_item_activity_categories_spinner);

			if (this.ParentView == null || this.titleEditText == null || this.shortDescriptionEditText == null ||
				this.isAvailableCheckbox == null || this.submitProgressBar == null || this.submitButton == null ||
				this.photoImageView == null || this.takePhotoButton == null || this.selectFileButton == null ||
				this.categoriesSpinner == null)
				return;

			this.submitProgressBar.Visibility = ViewStates.Gone;

			TextView titleBarTextView = this.SupportActionBar?.CustomView?.FindViewById<TextView>(Resource.Id.activity_title_bar_textview);
			if (titleBarTextView != null)
				titleBarTextView.Text = "Add Breakfast Menu Item";

			BindSubscriptions();
			IntiFlow();
		}

		private void IntiFlow()
		{
			if (this.categoriesSpinner.Adapter == null)
				this.categoriesSpinner.Adapter = new ArrayAdapter(this, Android.Resource.Layout.SimpleSpinnerDropDownItem, new List<string> { "Categories" });

			//Make an Async call to get the model from the server
			if (this.getMenuTask == null || this.getMenuTask.GetStatus() == AsyncTask.Status.Finished)
			{
				this.getMenuTask = new GetBreakfastMenuTask(this);
				this.getMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
			}
		}

		private void BindSubscriptions()
		{
			this.AddBreakfastMenuItemClickRegulator = new ClickRegulator();
			this.submitButton.Click += SubmitButton_Click;
			this.takePhotoButton.Click += TakePhotoButton_Click;
			this.selectFileButton.Click += SelectFileButton_Click;
		}

		private async void SelectFileButton_Click(object sender, EventArgs e)
		{
			if (this.AddBreakfastMenuItemClickRegulator.GetAndSet(nameof(AddBreakfastMenuItemActivity)))
				return;

			this.currentPhotoPath = null;
			await PickImage();
		}

		private async void TakePhotoButton_Click(object sender, EventArgs e)
		{
			if (this.AddBreakfastMenuItemClickRegulator.GetAndSet(nameof(AddBreakfastMenuItemActivity)))
				return;

			this.selectedFileResult = null;
			await TakePhoto();
		}

		private void SubmitButton_Click(object sender, EventArgs e)
		{
			if (this.AddBreakfastMenuItemClickRegulator.GetAndSet(nameof(AddBreakfastMenuItemActivity)))
				return;

			SubmitNewMenuItem();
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
				this.AddBreakfastMenuItemClickRegulator.Reset(nameof(AddBreakfastMenuItemActivity));
				return;
			}

			PermissionStatus storageStatus = await Permissions.CheckStatusAsync<Permissions.StorageWrite>();

			if (storageStatus != PermissionStatus.Granted)
			{
				storageStatus = await Permissions.RequestAsync<Permissions.StorageWrite>();
			}

			if (storageStatus != PermissionStatus.Granted)
			{
				this.AddBreakfastMenuItemClickRegulator.Reset(nameof(AddBreakfastMenuItemActivity));
				return;
			}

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
			else
			{
				this.AddBreakfastMenuItemClickRegulator.Reset(nameof(AddBreakfastMenuItemActivity));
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
					UIHelper.ShowSnackBar(this, this.GetString(Resource.String.general_error), Snackbar.LengthShort);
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

			this.AddBreakfastMenuItemClickRegulator.Reset(nameof(AddBreakfastMenuItemActivity));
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
			finally
			{
				this.AddBreakfastMenuItemClickRegulator.Reset(nameof(AddBreakfastMenuItemActivity));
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

		public void HandlePostBreakfastItemMenuModel(bool success, string message)
		{
			this.AddBreakfastMenuItemClickRegulator.Reset(nameof(AddBreakfastMenuItemActivity));

			this.submitProgressBar.Visibility = ViewStates.Gone;

			if (success && string.IsNullOrEmpty(message))
			{
				this.titleEditText.Text = string.Empty;
				this.shortDescriptionEditText.Text = string.Empty;
				this.isAvailableCheckbox.Checked = false;
				this.photoImageView.SetImageBitmap(null);
				this.categoriesSpinner.SetSelection(0);

				UIHelper.ShowSnackBar(this, "New breakfast menu item added!", Snackbar.LengthLong);
			}
			else
			{
				UIHelper.ShowSnackBar(this, "Error adding new breakfast menu item - please try again", Snackbar.LengthLong);
			}
		}

		public void HandleBreakfastMenu(BreakfastMenu BreakfastMenu, string message)
		{
			if (BreakfastMenu == null || !string.IsNullOrEmpty(message))
			{
				UIHelper.ShowSnackBar(this, !string.IsNullOrEmpty(message) ? message : this.GetString(Resource.String.general_error), Snackbar.LengthLong);
			}
			else
			{
				this.BreakfastMenu = BreakfastMenu;

				List<string> categories = BreakfastMenu.ToBreakfastMenuItemFlatModels().Where(menuItem => menuItem.IsCategory).OrderBy(category => category.CategoryOrder).Select(category => category.Title).ToList();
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

				int? selectedCategory = this.Intent?.GetIntExtra("SelectedBreakfastMenuCategory", 0);
				if (selectedCategory != null)
					this.categoriesSpinner.SetSelection((int)selectedCategory);

				if (this.categoriesSpinner.OnItemSelectedListener == null)
					this.categoriesSpinner.OnItemSelectedListener = new SpinnerSelectedListener(this);

			}
		}

		protected override void OnSaveInstanceState(Bundle outState)
		{
			Bundle existingExtras = this.Intent?.Extras ?? new Bundle();
			existingExtras.PutInt("SelectedBreakfastMenuCategory", this.categoriesSpinner.SelectedItemPosition);
			this.Intent?.PutExtras(existingExtras);
			base.OnSaveInstanceState(outState);
		}

		private void SubmitNewMenuItem()
		{
			if (this.categoriesSpinner.SelectedItemPosition == 0 ||
				string.IsNullOrEmpty(this.titleEditText.Text) ||
				string.IsNullOrEmpty(this.shortDescriptionEditText.Text))
			{
				UIHelper.ShowSnackBar(this, "Please provide valid information for all fields", Snackbar.LengthLong);
				return;
			}

			BreakfastMenuItemModel newItemModel = new BreakfastMenuItemModel
			{
				Title = this.titleEditText.Text,
				ShortDescription = this.shortDescriptionEditText.Text,
				Id = Guid.NewGuid().ToString(),
				IsAvailable = this.isAvailableCheckbox.Checked,
				CategoryId = this.BreakfastMenu.ToBreakfastMenuItemFlatModels().Where(menuItem => menuItem.IsCategory).OrderBy(category => category.CategoryOrder).ElementAt(this.categoriesSpinner.SelectedItemPosition - 1).Id,
				PhotoPath = this.currentPhotoPath
			};

			this.submitProgressBar.Visibility = ViewStates.Visible;
			this.submitMenuMenuTask = new SubmitBreakfastMenuItemTask(this, newItemModel, this.selectedFileResult);
			this.submitMenuMenuTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		protected override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		private void DisposeSubscriptions()
		{
			this.AddBreakfastMenuItemClickRegulator?.Dispose();
			this.AddBreakfastMenuItemClickRegulator = null;

			this.submitButton.Click -= SubmitButton_Click;
			this.takePhotoButton.Click -= TakePhotoButton_Click;
			this.selectFileButton.Click -= SelectFileButton_Click;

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
			existingExtras.PutInt("SelectedBreakfastMenuCategory", position);
			this.Intent?.PutExtras(existingExtras);
		}

		private class SubmitBreakfastMenuItemTask : AsyncTask
		{
			private WeakReference<AddBreakfastMenuItemActivity> _weakActivity;
			private BreakfastMenuItemModel _BreakfastMenuItemModel;
			private FileResult _selectedFileResult;
			private string message;
			private bool success;

			public SubmitBreakfastMenuItemTask(AddBreakfastMenuItemActivity activity, BreakfastMenuItemModel itemModel, FileResult selectedFileResult)
			{
				this._weakActivity = new WeakReference<AddBreakfastMenuItemActivity>(activity);
				this._BreakfastMenuItemModel = itemModel;
				this._selectedFileResult = selectedFileResult;
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					if (!string.IsNullOrWhiteSpace(this._BreakfastMenuItemModel.PhotoPath))
					{
						//Process the image
						BitmapFactory.Options bmOptions = new BitmapFactory.Options();
						bmOptions.InJustDecodeBounds = true;

						BitmapFactory.DecodeFile(this._BreakfastMenuItemModel.PhotoPath, bmOptions);

						int photoW = bmOptions.OutWidth;
						int photoH = bmOptions.OutHeight;

						BitmapFactory.Options savebmOptions = new BitmapFactory.Options();
						savebmOptions.InSampleSize = CalculateInSampleSize(photoW, photoH, 2400, 1600);
						savebmOptions.InJustDecodeBounds = false;

						Bitmap saveBitmap = BitmapFactory.DecodeFile(this._BreakfastMenuItemModel.PhotoPath, savebmOptions);
						Bitmap rotatedSavebitmap = RotateImageIfRequired(saveBitmap, this._BreakfastMenuItemModel.PhotoPath);
						Bitmap photoBitmap = rotatedSavebitmap ?? saveBitmap;

						using (MemoryStream stream = new MemoryStream())
						{
							photoBitmap.Compress(Bitmap.CompressFormat.Jpeg, 100, stream);
							byte[] bytes = stream.ToArray();
							this._BreakfastMenuItemModel.PhotoEncodedString = Convert.ToBase64String(bytes);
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
							this._BreakfastMenuItemModel.PhotoEncodedString = Convert.ToBase64String(bytes);
						}
					}

					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> PostBreakfastMenuModel = async () =>
					{
						string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

						string partnerToken = await SecureStorage.GetAsync("PartnerToken");
						httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

						string jsonContent = JsonConvert.SerializeObject(this._BreakfastMenuItemModel);
						StringContent content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

						HttpResponseMessage resultsResponse = await httpClient.PostAsync(Urls.GetPostBreakfastMenuItemUrl(), content); ;
					    
						if (resultsResponse.IsSuccessStatusCode)
						{
							this.success = true;
						}
						else
						{
							this.success = false;
							throw new Exception("False Returned by Server");
						}
					};

					PostBreakfastMenuModel().Wait();
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);

					this._weakActivity.TryGetTarget(out AddBreakfastMenuItemActivity activity);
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
				finally
				{
					httpClient?.Dispose();
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this._weakActivity.TryGetTarget(out AddBreakfastMenuItemActivity activity);
				activity?.HandlePostBreakfastItemMenuModel(this.success, this.message);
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

		private class GetBreakfastMenuTask : AsyncTask
		{
			private WeakReference<AddBreakfastMenuItemActivity> _weakActivity;
			private BreakfastMenu _BreakfastMenuModel;
			private string _message;

			public GetBreakfastMenuTask(AddBreakfastMenuItemActivity activity)
			{
				this._weakActivity = new WeakReference<AddBreakfastMenuItemActivity>(activity);
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> GetBreakfastMenuModel = async () =>
					{
						HttpResponseMessage resultsresponse = await httpClient.GetAsync(Urls.GetBreakfastMenuUrl());
						this._BreakfastMenuModel = JsonConvert.DeserializeObject<BreakfastMenu>(resultsresponse.Content.ReadAsStringAsync().Result);
					};

					GetBreakfastMenuModel().Wait();
				}
				catch (Exception ex)
				{
					this._weakActivity.TryGetTarget(out AddBreakfastMenuItemActivity activity);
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
				finally
				{
					httpClient?.Dispose();
				}
				return null;
			}

			protected override void OnPostExecute(Java.Lang.Object result)
			{
				this._weakActivity.TryGetTarget(out AddBreakfastMenuItemActivity activity);
				activity?.HandleBreakfastMenu(this._BreakfastMenuModel, this._message);
			}
		}

		private class SpinnerSelectedListener : Java.Lang.Object, AdapterView.IOnItemSelectedListener
		{
			private WeakReference<AddBreakfastMenuItemActivity> _weakActivity;

			public SpinnerSelectedListener(AddBreakfastMenuItemActivity activity)
			{
				this._weakActivity = new WeakReference<AddBreakfastMenuItemActivity>(activity);
			}

			public void OnItemSelected(AdapterView parent, View view, int position, long id)
			{
				this._weakActivity.TryGetTarget(out AddBreakfastMenuItemActivity activity);

				activity?.SpinnerValueSelected(position);
			}

			public void OnNothingSelected(AdapterView parent)
			{

			}
		}
	}
}