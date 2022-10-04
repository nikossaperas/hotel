using System;
using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.Graphics;
using Android.OS;
using Android.Views;
using Android.Widget;
using Framework.Models;
using Hotel.Integrated.Droid.Helpers;
using Microsoft.AppCenter.Crashes;
using AndroidX.Fragment.App;
using static Framework.Common.Enums;
using Resource = Hotel.Integrated.Droid.Resource;
using DialogFragment = AndroidX.Fragment.App.DialogFragment;

namespace Hotel.Integrated.Droid.CustomViews
{
	public class MapDialogFragment : DialogFragment, IOnMapReadyCallback
	{
		private GoogleMap googleMap;
		private TransferRequest transferRequestModel;
		private MapView mapView;		

		public MapDialogFragment(TransferRequest model)
		{
			this.transferRequestModel = model;
		}

		public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
		{
			View view = inflater.Inflate(Resource.Layout.alert_dialog_map, container, false);
			this.mapView = view?.FindViewById(Resource.Id.alert_dialog_map_container) as MapView;
			this.mapView?.OnCreate(savedInstanceState);
			this.mapView?.GetMapAsync(this);

			return view;
		}

		public override void OnViewCreated(View view, Bundle savedInstanceState)
		{
			base.OnViewCreated(view, savedInstanceState);
		
			TextView pickupAddressTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_pickupaddress_textview);
			TextView destinationAddressTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_destinationaddress_textview);
			TextView statusTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_status_textview);
			TextView requestTimeTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_requesttime_textview);
			TextView reservationCodeTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_reservationcode_textview);
			TextView costTextView = base.View.FindViewById<TextView>(Resource.Id.alert_dialog_map_cost_textview);

			if (pickupAddressTextView == null || destinationAddressTextView == null || statusTextView==null ||
			    requestTimeTextView==null || reservationCodeTextView==null || costTextView==null)
				return;

			pickupAddressTextView.TextFormatted = UIHelper.GetBoldPartString("PickUp Location:", this.transferRequestModel.PickUpAddress.Trim());
			destinationAddressTextView.TextFormatted = UIHelper.GetBoldPartString("Destination Location:", this.transferRequestModel.DestinationAddress.Trim());
			statusTextView.TextFormatted = UIHelper.GetBoldPartString("Status:", this.transferRequestModel.Status.ToString());
			requestTimeTextView.TextFormatted = UIHelper.GetBoldPartString("Request Time: ", DroidUtils.GetDateStringFromUnixTimeMilliseconds(this.transferRequestModel.RequestTime));
			reservationCodeTextView.TextFormatted = UIHelper.GetBoldPartString("Reservation Code:", this.transferRequestModel.ReservationCode);
			costTextView.TextFormatted = UIHelper.GetBoldPartString("Cost:", this.transferRequestModel.Total + " €");
		}

		public override void OnResume()
		{
			this.mapView.OnResume();
			base.OnResume();
		}

		public void DisposeSubscriptions()
		{
			this.googleMap.SetOnMapLoadedCallback(null);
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

		public void OnMapReady(GoogleMap map)
		{
			this.googleMap = map;
			this.googleMap.MapType = GoogleMap.MapTypeNormal;

			//Append the markers 
			LatLng pickupLatLng = new LatLng(double.Parse(this.transferRequestModel.PickUpLat), double.Parse(this.transferRequestModel.PickUpLng));
			LatLng destinationLatLng = new LatLng(double.Parse(this.transferRequestModel.DestinationLat), double.Parse(this.transferRequestModel.DestinationLng));
						
			AddMarkerOnMap(TransferRequestMode.PickUp, pickupLatLng);
			AddMarkerOnMap(TransferRequestMode.Destination, destinationLatLng);

			this.googleMap.SetOnMapLoadedCallback(new MapLoadedListener(this.googleMap, pickupLatLng, destinationLatLng));
		}

		private void AddMarkerOnMap(TransferRequestMode mode, LatLng setLatLng)
		{
			MarkerOptions currentLocationMarkerOptions = new MarkerOptions();
			currentLocationMarkerOptions.SetPosition(setLatLng);

			Bitmap bitmap = BitmapFactory.DecodeResource(base.Context.Resources,
				mode == TransferRequestMode.PickUp ? Resource.Drawable.pick_up : Resource.Drawable.destination);

			if (bitmap != null)
			{
				Bitmap smallMarker = Bitmap.CreateScaledBitmap(bitmap, 125, 125, false);
				BitmapDescriptor smallMarkerIcon = BitmapDescriptorFactory.FromBitmap(smallMarker);

				currentLocationMarkerOptions.SetIcon(smallMarkerIcon);
			}

			currentLocationMarkerOptions.Draggable(false);

			googleMap.AddMarker(currentLocationMarkerOptions);
		}

		private class MapLoadedListener : Java.Lang.Object, GoogleMap.IOnMapLoadedCallback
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
					catch (Exception ex)
					{
						Crashes.TrackError(ex);
					}
				}
			}		
		}
	}
}