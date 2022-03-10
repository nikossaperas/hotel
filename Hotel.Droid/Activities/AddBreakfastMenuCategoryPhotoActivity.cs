using System.Linq;
using System.Reactive.Linq;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;
using Framework.Models;
using Newtonsoft.Json;
using Android.Content;
using Framework.Helpers;
using Google.Android.Material.Snackbar;
using Hotel.Droid.Helpers;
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
using Android.Provider;
using Android.Media;
using Stream = System.IO.Stream;

namespace Hotel.Droid.Activities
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

		private SubmitBreakfastCategoryPhotoTask SubmitCategoryPhotoTask { get;set; }

		private static int REQUEST_IMAGE_CAPTURE = 1;
		private string currentPhotoPath;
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
				titleBarTextView.Text = "Breakfast Menu Category Photo";

			BindSubscriptions();
			InitFlow();
		}

		private void InitFlow()
		{			
			this.CategoryImageView.SetImageBitmap(null);
			
			Task.Run(async () => {

				string imageName = Utils.GetImageFileNameFromTitle(this.MenuCategoryModel.Name);

				var imagePixelsHeight = DroidUtils.GetPixelsFromDP(this, 200);
				var imagePixelsWidth = 0;

				var drawable = await ImageService.Instance
					 .LoadUrl(Urls.GetBreakfastImageUrl(imageName, imagePixelsWidth, imagePixelsHeight))
					 .DownSample(imagePixelsWidth, imagePixelsHeight)
					 .Retry(Constants.ImageRetryAttempts)
					 .AsBitmapDrawableAsync();

				if(drawable!=null)
				{
					MainThread.BeginInvokeOnMainThread(() => { 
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

		private void SaveImageButton_Click(object sender, EventArgs e)
		{
			if (this.AddBreakfastMenuCategoryPhotoClickRegulator.GetAndSet(nameof(AddBreakfastMenuCategoryPhotoActivity)))
				return;

			SubmitCategoryPhoto();
		}

		private void SubmitCategoryPhoto()
		{
			this.SaveImageProgressBar.Visibility = ViewStates.Visible;
			this.SubmitCategoryPhotoTask = new SubmitBreakfastCategoryPhotoTask(this,this.MenuCategoryModel.Name,this.currentPhotoPath, this.selectedFileResult);
			this.SubmitCategoryPhotoTask.ExecuteOnExecutor(AsyncTask.ThreadPoolExecutor);
		}

		private async void SelectFileImageButton_Click(object sender, EventArgs e)
		{
			if (this.AddBreakfastMenuCategoryPhotoClickRegulator.GetAndSet(nameof(AddBreakfastMenuCategoryPhotoActivity)))
				return;

			this.currentPhotoPath = null;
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
				this.AddBreakfastMenuCategoryPhotoClickRegulator.Reset(nameof(AddBreakfastMenuCategoryPhotoActivity));
			}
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

		public void HandlePostBreakfastCategoryPhoto(bool success,string message)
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

		private class SubmitBreakfastCategoryPhotoTask : AsyncTask
		{
			private WeakReference<AddBreakfastMenuCategoryPhotoActivity> _weakActivity;
			private string _contentPhotoPath;
			private FileResult _selectedFileResult;
			private string _categoryName;
			private string message;
			private bool success;
			
			public SubmitBreakfastCategoryPhotoTask(AddBreakfastMenuCategoryPhotoActivity activity,string categoryName, string contentPhotoPath, FileResult selectedFileResult)
			{
				this._weakActivity = new WeakReference<AddBreakfastMenuCategoryPhotoActivity>(activity);
				this._categoryName = categoryName;
				this._contentPhotoPath = contentPhotoPath;
				this._selectedFileResult = selectedFileResult;
				
			}

			protected override Java.Lang.Object DoInBackground(params Java.Lang.Object[] @params)
			{
				HotelHttpClient httpClient = null;
				try
				{
					string photoEncodedString = null;

					if (!string.IsNullOrWhiteSpace(this._contentPhotoPath))
					{
						//Process the image
						BitmapFactory.Options bmOptions = new BitmapFactory.Options();
						bmOptions.InJustDecodeBounds = true;

						BitmapFactory.DecodeFile(this._contentPhotoPath, bmOptions);

						int photoW = bmOptions.OutWidth;
						int photoH = bmOptions.OutHeight;

						BitmapFactory.Options savebmOptions = new BitmapFactory.Options();
						savebmOptions.InSampleSize = CalculateInSampleSize(photoW, photoH, 2400, 1600);
						savebmOptions.InJustDecodeBounds = false;

						Bitmap saveBitmap = BitmapFactory.DecodeFile(this._contentPhotoPath, savebmOptions);
						Bitmap rotatedSavebitmap = RotateImageIfRequired(saveBitmap, this._contentPhotoPath);
						Bitmap photoBitmap = rotatedSavebitmap ?? saveBitmap;

						using (MemoryStream stream = new MemoryStream())
						{
							photoBitmap.Compress(Bitmap.CompressFormat.Jpeg, 100, stream);
							byte[] bytes = stream.ToArray();
							
							photoEncodedString = Convert.ToBase64String(bytes);
						}
					}
					else if (this._selectedFileResult != null)
					{
						byte[] bytes = null;
						Func<Task> loadImage = async () =>
						{
							System.IO.Stream stream = await this._selectedFileResult.OpenReadAsync();

							using (MemoryStream ms = new MemoryStream())
							{
								await stream.CopyToAsync(ms);
								bytes = ms.ToArray();
							}
						};

						loadImage().Wait();

						if (bytes != null)
						{
							photoEncodedString = Convert.ToBase64String(bytes);
						}
					}

					httpClient = new HotelHttpClient(new Xamarin.Android.Net.AndroidClientHandler());

					Func<Task> PostBreakfastCategoryPhoto = async () =>
					{
						string serverApiToken = await SecureStorage.GetAsync("ServerAPIToken");
						httpClient.DefaultRequestHeaders.Add("ServerAPIToken", serverApiToken);

						string partnerToken = await SecureStorage.GetAsync("PartnerToken");
						httpClient.DefaultRequestHeaders.Add("PartnerToken", partnerToken);

						string jsonContent = JsonConvert.SerializeObject(new BreakfastMenuCategoryModel { PhotoEncodedString = photoEncodedString, Name = this._categoryName });
						StringContent content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

						HttpResponseMessage resultsResponse = await httpClient.PostAsync(Urls.GetPostBreakfastCategoryPhotoUrl(), content); ;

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

					PostBreakfastCategoryPhoto().Wait();
				}
				catch (Exception ex)
				{
					Crashes.TrackError(ex);

					this._weakActivity.TryGetTarget(out AddBreakfastMenuCategoryPhotoActivity activity);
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
				this._weakActivity.TryGetTarget(out AddBreakfastMenuCategoryPhotoActivity activity);
				activity?.HandlePostBreakfastCategoryPhoto(this.success, this.message);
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
	}
}