using System;
using Android.App;
using Android.Content;
using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Support.V4.App;
using Android.Widget;
using Framework.Common;
using Framework.Models;
using Hotel.Droid.Helpers;

namespace Hotel.Droid.CustomViews
{
	public class MapDialog : Dialog, IOnMapReadyCallback
	{		
		private GoogleMap mMap;
		private TransferRequest transferRequestModel;	

		public MapDialog(Activity activity,TransferRequest model) : base(activity)
		{
			this.transferRequestModel = model;
			base.SetOnShowListener(new MapDialogShownListener(activity));
			base.SetOnDismissListener(new MapDialogDissmissListener());
		}
		
		protected override void OnCreate(Bundle savedInstanceState)
		{
			//PUT it here may be?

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
		
		public void OnMapReady(GoogleMap googleMap)
		{
			googleMap.MapType = GoogleMap.MapTypeNormal;

			mMap = googleMap;		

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
			mMap.AnimateCamera(cameraUpdate);
			
			TextView pickupAddressTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_pickupaddress_textview);
			pickupAddressTextView.Text = this.transferRequestModel.PickUpAddress;

			TextView destinationAddressTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_destinationaddress_textview);
			destinationAddressTextView.Text = this.transferRequestModel.DestinationAddress;

			TextView statusTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_status_textview);
			statusTextView.Text = "Status:" + this.transferRequestModel.Status.ToString();

			TextView requestTimeTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_requesttime_textview);
			requestTimeTextView.Text = "Request Time:" + DroidUtils.GetDateStringFromUnixTimeMilliseconds(this.transferRequestModel.RequestTime);
			
			TextView reservationcodeTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_reservationcode_textview);
			reservationcodeTextView.Text = "Reservation Code:" + this.transferRequestModel.ReservationCode;

			TextView costTextView = base.FindViewById<TextView>(Resource.Id.alert_dialog_map_cost_textview);
			costTextView.Text = "Cost:" + this.transferRequestModel.Total + " €";
		}

		private void AddMarkerOnMap(Enums.TransferRequestMode mode, LatLng setLatLng)
		{
			MarkerOptions currentlocationMarkerOptions = new MarkerOptions();
			currentlocationMarkerOptions.SetPosition(setLatLng);
			
			Bitmap smallMarker = Bitmap.CreateScaledBitmap(BitmapFactory.DecodeResource(base.Context.Resources, mode == Enums.TransferRequestMode.PickUp ? Resource.Drawable.pick_up : Resource.Drawable.destination), 125, 125, false);
			BitmapDescriptor smallMarkerIcon = BitmapDescriptorFactory.FromBitmap(smallMarker);

			currentlocationMarkerOptions.SetIcon(smallMarkerIcon);
			currentlocationMarkerOptions.Draggable(false);

			 mMap.AddMarker(currentlocationMarkerOptions);			
		}

		public void DisposeSubscriptions()
		{
			base.SetOnShowListener(null);
			this.mMap = null;
			this.transferRequestModel = null;
		}
	}

	public class MapDialogShownListener : Java.Lang.Object, IDialogInterfaceOnShowListener
	{
		private WeakReference<Activity> parentActivityReference;
		

		public MapDialogShownListener(Activity activity)
		{		
			this.parentActivityReference = new WeakReference<Activity>(activity);
		}

		public void OnShow(IDialogInterface dialog)
		{
			Activity currentactivity = null;
			if (parentActivityReference != null && parentActivityReference.TryGetTarget(out currentactivity))
			{
				if (currentactivity != null)
				{					
					CustomMapFragment mapFragment = ((FragmentActivity)currentactivity).SupportFragmentManager.FindFragmentById(Resource.Id.alert_dialog_map_container) as CustomMapFragment;
					mapFragment?.GetMapAsync(dialog as IOnMapReadyCallback);
				}
			}
		}
	}

	public class MapDialogDissmissListener : Java.Lang.Object, IDialogInterfaceOnDismissListener
	{
		public void OnDismiss(IDialogInterface dialog)
		{
			(dialog as MapDialog).DisposeSubscriptions();
		}
	}
}