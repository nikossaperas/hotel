using System;
using Android.App;
using Android.Content;
using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Widget;
using AndroidX.Fragment.App;
using Framework.Common;
using Framework.Models;
using Hotel.Integrated.Droid.Helpers;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.CustomViews
{
	public class MapDialog : Dialog, IOnMapReadyCallback
	{
		private GoogleMap googleMap;
		private TransferRequest transferRequestModel;

		public MapDialog(Activity activity, TransferRequest model) : base(activity)
		{
			this.transferRequestModel = model;
			base.SetOnShowListener(new MapDialogShownListener(activity));
			base.SetOnDismissListener(new MapDialogDismissListener());
		}

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);
		}

		public MapDialog(Context context) : base(context)
		{

		}

		public MapDialog(IntPtr javaReference, JniHandleOwnership transfer) : base(javaReference, transfer)
		{
		}

		public MapDialog(Context context, int themeResId) : base(context, themeResId)
		{
		}

		public MapDialog(Context context, bool cancelable, IDialogInterfaceOnCancelListener cancelListener) : base(context, cancelable, cancelListener)
		{
		}

		public MapDialog(Context context, bool cancelable, EventHandler cancelHandler) : base(context, cancelable, cancelHandler)
		{
		}

		public void OnMapReady(GoogleMap map)
		{
			googleMap.MapType = GoogleMap.MapTypeNormal;

			this.googleMap = map;

			//Append the markers 
			LatLng pickupLatLng = new LatLng(double.Parse(this.transferRequestModel.PickUpLat), double.Parse(this.transferRequestModel.PickUpLng));
			LatLng destinationLatLng = new LatLng(double.Parse(this.transferRequestModel.DestinationLat), double.Parse(this.transferRequestModel.DestinationLng));

			AddMarkerOnMap(Enums.TransferRequestMode.PickUp, pickupLatLng);
			AddMarkerOnMap(Enums.TransferRequestMode.Destination, destinationLatLng);

			LatLngBounds.Builder builder = new LatLngBounds.Builder();
			builder.Include(pickupLatLng);
			builder.Include(destinationLatLng);
			LatLngBounds bounds = builder.Build();

			//Zoom out so that the route is visible
			int padding = 150; // offset from edges of the map in pixels
			CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngBounds(bounds, padding);
			this.googleMap.AnimateCamera(cameraUpdate);

			TextView pickupAddressTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_pickupaddress_textview);
			TextView destinationAddressTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_destinationaddress_textview);
			TextView statusTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_status_textview);
			TextView requestTimeTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_requesttime_textview);
			TextView reservationCodeTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_reservationcode_textview);
			TextView costTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_cost_textview);

			if (pickupAddressTextView == null || destinationAddressTextView == null || statusTextView == null || 
			    requestTimeTextView == null || reservationCodeTextView == null || costTextView == null)
				return;

			pickupAddressTextView.Text = this.transferRequestModel.PickUpAddress;

			destinationAddressTextView.Text = this.transferRequestModel.DestinationAddress;

			statusTextView.Text = "Status:" + this.transferRequestModel.Status.ToString();

			requestTimeTextView.Text = "Request Time:" + DroidUtils.GetDateStringFromUnixTimeMilliseconds(this.transferRequestModel.RequestTime);

			reservationCodeTextView.Text = "Reservation Code:" + this.transferRequestModel.ReservationCode;

			costTextView.Text = "Cost:" + this.transferRequestModel.Total + " €";
		}

		private void AddMarkerOnMap(Enums.TransferRequestMode mode, LatLng setLatLng)
		{
			MarkerOptions currentLocationMarkerOptions = new MarkerOptions();
			currentLocationMarkerOptions.SetPosition(setLatLng);

			Bitmap bitmap = BitmapFactory.DecodeResource(base.Context.Resources,
				mode == Enums.TransferRequestMode.PickUp ? Resource.Drawable.pick_up : Resource.Drawable.destination);

			if (bitmap != null)
			{
				Bitmap smallMarker = Bitmap.CreateScaledBitmap(bitmap, 125, 125, false);
				BitmapDescriptor smallMarkerIcon = BitmapDescriptorFactory.FromBitmap(smallMarker);
				currentLocationMarkerOptions.SetIcon(smallMarkerIcon);
			}

			currentLocationMarkerOptions.Draggable(false);

			googleMap.AddMarker(currentLocationMarkerOptions);
		}

		public void DisposeSubscriptions()
		{
			base.SetOnShowListener(null);
			this.googleMap = null;
			this.transferRequestModel = null;
		}
	}

	public class MapDialogShownListener : Java.Lang.Object, IDialogInterfaceOnShowListener
	{
		private WeakReference<Activity> weakParentActivityReference;


		public MapDialogShownListener(Activity activity)
		{
			this.weakParentActivityReference = new WeakReference<Activity>(activity);
		}

		public void OnShow(IDialogInterface dialog)
		{
			this.weakParentActivityReference.TryGetTarget(out Activity currentActivity);

			if (currentActivity != null)
			{
				CustomMapFragment mapFragment = ((FragmentActivity)currentActivity).SupportFragmentManager.FindFragmentById(Resource.Id.alert_dialog_map_container) as CustomMapFragment;
				mapFragment?.GetMapAsync(dialog as IOnMapReadyCallback);
			}
		}
	}

	public class MapDialogDismissListener : Java.Lang.Object, IDialogInterfaceOnDismissListener
	{
		public void OnDismiss(IDialogInterface dialog)
		{
			(dialog as MapDialog)?.DisposeSubscriptions();
		}
	}
}