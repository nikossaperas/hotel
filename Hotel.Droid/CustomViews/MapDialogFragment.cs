using System;
using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Android.Widget;
using Framework.Models;
using Hotel.Droid.Helpers;
using static Framework.Common.Enums;

namespace Hotel.Droid.CustomViews
{
	public class MapDialogFragment : Android.Support.V4.App.DialogFragment, IOnMapReadyCallback
	{
		private GoogleMap mMap;
		private TransferRequest transferRequestModel;
		private MapView mapView;		

		public MapDialogFragment(TransferRequest model)
		{
			this.transferRequestModel = model;
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			View view = inflater.Inflate(Resource.Layout.alert_dialog_map, container, false);
			this.mapView = view.FindViewById(Resource.Id.alert_dialog_map_container) as MapView;
			this.mapView?.OnCreate(savedInstanceState);
			this.mapView?.GetMapAsync(this);

			return view;
		}

		public override void OnViewCreated(View view, Bundle savedInstanceState)
		{
			base.OnViewCreated(view, savedInstanceState);
		
			TextView pickupAddressTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_pickupaddress_textview);
			pickupAddressTextView.TextFormatted = UIHelper.GetBoldPartString("PickUp Location:", this.transferRequestModel.PickUpAddress.Trim());

			TextView destinationAddressTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_destinationaddress_textview);
			destinationAddressTextView.TextFormatted = UIHelper.GetBoldPartString("Destination Location:", this.transferRequestModel.DestinationAddress.Trim());

			TextView statusTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_status_textview);
			statusTextView.TextFormatted = UIHelper.GetBoldPartString("Status:", this.transferRequestModel.Status.ToString());

			TextView requestTimeTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_requesttime_textview);
			requestTimeTextView.TextFormatted = UIHelper.GetBoldPartString("Request Time: ", DroidUtils.GetDateStringFromUnixTimeMilliseconds(this.transferRequestModel.RequestTime));

			TextView reservationcodeTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_reservationcode_textview);
			reservationcodeTextView.TextFormatted = UIHelper.GetBoldPartString("Reservation Code:", this.transferRequestModel.ReservationCode);

			TextView costTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_cost_textview);
			costTextView.TextFormatted = UIHelper.GetBoldPartString("Cost:", this.transferRequestModel.Total + " €");
		}

		public override void OnResume()
		{
			this.mapView.OnResume();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			this.mMap.SetOnMapLoadedCallback(null);
		}

		public override void OnStop()
		{
			DisposeSubscriptions();
			base.OnStop();
		}

		public override void OnDestroy()
		{
			base.OnDestroy();
			this.mapView.OnDestroy();
		}

		public override void OnLowMemory()
		{
			base.OnLowMemory();
		    this.mapView.OnLowMemory();
		}

		public void OnMapReady(GoogleMap googleMap)
		{
			googleMap.MapType = GoogleMap.MapTypeNormal;

			this.mMap = googleMap;

			//Append the markers 
			LatLng pickupLatLng = new LatLng(double.Parse(this.transferRequestModel.PickUpLat), double.Parse(this.transferRequestModel.PickUpLng));
			LatLng destinationLatLng = new LatLng(double.Parse(this.transferRequestModel.DestinationLat), double.Parse(this.transferRequestModel.DestinationLng));
						
			AddMarkerOnMap(TransferRequestMode.PickUp, pickupLatLng);
			AddMarkerOnMap(TransferRequestMode.Destination, destinationLatLng);

			this.mMap.SetOnMapLoadedCallback(new MapLoadedListener(this.mMap, pickupLatLng, destinationLatLng));
		}

		private void AddMarkerOnMap(TransferRequestMode mode, LatLng setLatLng)
		{
			MarkerOptions currentlocationMarkerOptions = new MarkerOptions();
			currentlocationMarkerOptions.SetPosition(setLatLng);

			Bitmap smallMarker = Bitmap.CreateScaledBitmap(BitmapFactory.DecodeResource(base.Context.Resources, mode == TransferRequestMode.PickUp ? Resource.Drawable.pick_up : Resource.Drawable.destination), 125, 125, false);
			BitmapDescriptor smallMarkerIcon = BitmapDescriptorFactory.FromBitmap(smallMarker);

			currentlocationMarkerOptions.SetIcon(smallMarkerIcon);
			currentlocationMarkerOptions.Draggable(false);

			mMap.AddMarker(currentlocationMarkerOptions);
		}
	}

	public class MapLoadedListener : Java.Lang.Object, GoogleMap.IOnMapLoadedCallback
	{
		private WeakReference<GoogleMap> googleMap;
		private LatLng pickUpLatLng;
		private LatLng destinationLatLng;

		public MapLoadedListener(GoogleMap map,LatLng pickUp,LatLng destination)
		{
			this.googleMap = new WeakReference<GoogleMap>(map);
			this.pickUpLatLng = pickUp;
			this.destinationLatLng = destination;
		}

		public void OnMapLoaded()
		{
			this.googleMap.TryGetTarget(out GoogleMap mMap);
			if (mMap != null)
			{
				LatLngBounds.Builder builder = new LatLngBounds.Builder();
				builder.Include(this.pickUpLatLng);
				builder.Include(this.destinationLatLng);
				LatLngBounds bounds = builder.Build();
				try
				{					
					//Zoom out so that the route is visible
					int padding = 150; // offset from edges of the map in pixels
					CameraUpdate cameraUpdate = CameraUpdateFactory.NewLatLngBounds(bounds, padding);
					mMap.AnimateCamera(cameraUpdate);
				}
				catch (Exception)
				{
					
				}
			}
		}		
	}
}