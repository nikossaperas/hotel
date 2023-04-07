using System;
using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.OS;
using Android.Views;
using Framework.Common;

namespace Hotel.Droid.Fragments
{
    public class ThingsToDoMapFragment : AbstractFragment, IOnMapReadyCallback
    {
        private SupportMapFragment mapFrag;

        public ThingsToDoMapFragment()
        {
            // Required empty public constructor
        }

        public override View OnCreateView(LayoutInflater inflater, ViewGroup container, Bundle savedInstanceState)
        {
            return inflater.Inflate(Resource.Layout.fragment_thingstodomap, container, false);
        }

        public void Init()
        {
            GoogleMapOptions options = new GoogleMapOptions()
                .InvokeMapType(GoogleMap.MapTypeNormal)
                .InvokeZoomControlsEnabled(true);

            this.mapFrag = SupportMapFragment.NewInstance(options);
            this.Activity.SupportFragmentManager.BeginTransaction().Add(Resource.Id.things_to_do_map_container, mapFrag, "things_to_do_map_fragment").Commit();
            mapFrag.GetMapAsync(this);          
        }

        public void OnMapReady(GoogleMap map)
        {
            LatLng location = new LatLng(Constants.HotelLatitude, Constants.HotelLongitude);
            MarkerOptions markerOpt1 = new MarkerOptions();
            markerOpt1.SetPosition(location);
            markerOpt1.SetTitle(Constants.HotelName);
            map.AddMarker(markerOpt1);

            //RIZES
            LatLng Rizeslocation = new LatLng(37.458136, 25.403504);
            MarkerOptions RizesmarkerOpt = new MarkerOptions();
            RizesmarkerOpt.SetPosition(Rizeslocation);
            RizesmarkerOpt.SetTitle("Rizes");
            RizesmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(RizesmarkerOpt);

            //Vioma
            LatLng Viomalocation = new LatLng(37.459764, 25.408292);
            MarkerOptions ViomamarkerOpt = new MarkerOptions();
            ViomamarkerOpt.SetPosition(Viomalocation);
            ViomamarkerOpt.SetTitle("Vioma");
            ViomamarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(ViomamarkerOpt);

            //HorseLand
            LatLng HorseLandlocation = new LatLng(37.461301, 25.414359);
            MarkerOptions HorseLandmarkerOpt = new MarkerOptions();
            HorseLandmarkerOpt.SetPosition(HorseLandlocation);
            HorseLandmarkerOpt.SetTitle("Horse Land");
            HorseLandmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(HorseLandmarkerOpt);

            //Restaurants

            //Georgias Garden 
            LatLng Vardarislocation = new LatLng(37.446206, 25.328396);
            MarkerOptions VardarismarkerOpt = new MarkerOptions();
            VardarismarkerOpt.SetPosition(Vardarislocation);
            VardarismarkerOpt.SetTitle("Georgias Garden");
            VardarismarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(VardarismarkerOpt);

            //Odos Araxame
            LatLng OdosAraxamelocation = new LatLng(37.447582, 25.391094);
            MarkerOptions OdosAraxamelocationOpt = new MarkerOptions();
            OdosAraxamelocationOpt.SetPosition(OdosAraxamelocation);
            OdosAraxamelocationOpt.SetTitle("Odos Araxame");
            OdosAraxamelocationOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(OdosAraxamelocationOpt);

            //Tsaf
            LatLng Tsaflocation = new LatLng(37.447258, 25.391016);
            MarkerOptions TsafmarkerOpt = new MarkerOptions();
            TsafmarkerOpt.SetPosition(Tsaflocation);
            TsafmarkerOpt.SetTitle("Tsaf");
            TsafmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(TsafmarkerOpt);

            //Limnios Tavern
            LatLng Limnioslocation = new LatLng(37.470111, 25.320647);
            MarkerOptions LimniosmarkerOpt = new MarkerOptions();
            LimniosmarkerOpt.SetPosition(Limnioslocation);
            LimniosmarkerOpt.SetTitle("Limnios Tavern");
            LimniosmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(LimniosmarkerOpt);

            //Baboulas
            LatLng Baboulaslocation = new LatLng(37.449545, 25.329542);
            MarkerOptions BaboulasmarkerOpt = new MarkerOptions();
            BaboulasmarkerOpt.SetPosition(Baboulaslocation);
            BaboulasmarkerOpt.SetTitle("Baboulas Tavern");
            BaboulasmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(BaboulasmarkerOpt);

            //Obati
            LatLng Obatilocation = new LatLng(37.427586, 25.333433);
            MarkerOptions ObatimarkerOpt = new MarkerOptions();
            ObatimarkerOpt.SetPosition(Obatilocation);
            ObatimarkerOpt.SetTitle("Obati");
            ObatimarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(ObatimarkerOpt);

            //Dangelo 
            LatLng Dangelolocation = new LatLng(37.443592, 25.327176);
            MarkerOptions DangleomarkerOpt = new MarkerOptions();
            DangleomarkerOpt.SetPosition(Dangelolocation);
            DangleomarkerOpt.SetTitle("Dangelo");
            DangleomarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(DangleomarkerOpt);

            //Casa Di giorgio
            LatLng CasaDiGiorgiolocation = new LatLng(37.445599, 25.326966);
            MarkerOptions CasaDiGiorgiomarkerOpt = new MarkerOptions();
            CasaDiGiorgiomarkerOpt.SetPosition(CasaDiGiorgiolocation);
            CasaDiGiorgiomarkerOpt.SetTitle("Casa di Giorgio");
            CasaDiGiorgiomarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(DangleomarkerOpt);

            //Tokyo Joe 
            LatLng TokyoJoelocation = new LatLng(37.434233, 25.331670);
            MarkerOptions TokyoJoemarkerOpt = new MarkerOptions();
            TokyoJoemarkerOpt.SetPosition(TokyoJoelocation);
            TokyoJoemarkerOpt.SetTitle("Tokyo Joe");
            TokyoJoemarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(TokyoJoemarkerOpt);

            //Museums

            //Tourliani Monastery
            LatLng Tourlianilocation = new LatLng(37.447609, 25.391865);
            MarkerOptions TourlianimarkerOpt = new MarkerOptions();
            TourlianimarkerOpt.SetPosition(Tourlianilocation);
            TourlianimarkerOpt.SetTitle("Tourliani Monastery");
            TourlianimarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(TourlianimarkerOpt);

            //Municipal Gallery
            LatLng Municipallocation = new LatLng(37.446068, 25.327433);
            MarkerOptions MunicipalmarkerOpt = new MarkerOptions();
            MunicipalmarkerOpt.SetPosition(Municipallocation);
            MunicipalmarkerOpt.SetTitle("Municipal Gallery");
            MunicipalmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(MunicipalmarkerOpt);

            //Archeological Museum of Mykonos
            LatLng ArcheologicalMuseumlocation = new LatLng(37.450010, 25.329389);
            MarkerOptions ArcheologicalMuseummarkerOpt = new MarkerOptions();
            ArcheologicalMuseummarkerOpt.SetPosition(ArcheologicalMuseumlocation);
            ArcheologicalMuseummarkerOpt.SetTitle("Archeological Museum of Mykonos");
            ArcheologicalMuseummarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(ArcheologicalMuseummarkerOpt);

            //Folklore Museum of Mykonos
            LatLng FolkloreMuseumlocation = new LatLng(37.447460, 25.325916);
            MarkerOptions FolkloreMuseummarkerOpt = new MarkerOptions();
            FolkloreMuseummarkerOpt.SetPosition(FolkloreMuseumlocation);
            FolkloreMuseummarkerOpt.SetTitle("Folklore Museum of Mykonos");
            FolkloreMuseummarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(FolkloreMuseummarkerOpt);

            //Milos Boni 
            LatLng MilosBonilocation = new LatLng(37.446599, 25.330886);
            MarkerOptions MilosBonimarkerOpt = new MarkerOptions();
            MilosBonimarkerOpt.SetPosition(MilosBonilocation);
            MilosBonimarkerOpt.SetTitle("Boni's Windmill");
            MilosBonimarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(MilosBonimarkerOpt);

            //Maritime Museum of Mykonos
            LatLng MaritimeMuseumlocation = new LatLng(37.445245, 25.328406);
            MarkerOptions MaritimeMuseummarkerOpt = new MarkerOptions();
            MaritimeMuseummarkerOpt.SetPosition(MaritimeMuseumlocation);
            MaritimeMuseummarkerOpt.SetTitle("Maritime Museum of Mykonos");
            MaritimeMuseummarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(MaritimeMuseummarkerOpt);

            //“Lena’s House” Museum
            LatLng LenasHouseMuseumlocation = new LatLng(37.445320, 25.328513);
            MarkerOptions LenasHouseMuseummarkerOpt = new MarkerOptions();
            LenasHouseMuseummarkerOpt.SetPosition(LenasHouseMuseumlocation);
            LenasHouseMuseummarkerOpt.SetTitle("Lena’s House Museum");
            LenasHouseMuseummarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(LenasHouseMuseummarkerOpt);

            //Souvenirs

            //T-Bar Mykonos
            LatLng TBarlocation = new LatLng(37.446956, 25.328898);
            MarkerOptions TBarmarkerOpt = new MarkerOptions();
            TBarmarkerOpt.SetPosition(TBarlocation);
            TBarmarkerOpt.SetTitle("T-Bar Mykonos");
            TBarmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(TBarmarkerOpt);

            //Mykonos Farmers
            LatLng MykonosFarmerslocation = new LatLng(37.419939, 25.333186);
            MarkerOptions MykonosFarmersmarkerOpt = new MarkerOptions();
            MykonosFarmersmarkerOpt.SetPosition(MykonosFarmerslocation);
            MykonosFarmersmarkerOpt.SetTitle("Mykonos Farmers");
            MykonosFarmersmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(MykonosFarmersmarkerOpt);

            //Kipos Xidaki
            LatLng KiposXidakilocation = new LatLng(37.417552, 25.358707);
            MarkerOptions KiposXidakimarkerOpt = new MarkerOptions();
            KiposXidakimarkerOpt.SetPosition(KiposXidakilocation);
            KiposXidakimarkerOpt.SetTitle("Kipos Xidaki");
            KiposXidakimarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(KiposXidakimarkerOpt);

            //Beer Mikonu
            LatLng BeerMikonulocation = new LatLng(37.447326, 25.344202);
            MarkerOptions BeerMikonumarkerOpt = new MarkerOptions();
            BeerMikonumarkerOpt.SetPosition(BeerMikonulocation);
            BeerMikonumarkerOpt.SetTitle("Beer Mikonu");
            BeerMikonumarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(BeerMikonumarkerOpt);

            //Triciclo
            LatLng Triciclolocation = new LatLng(37.447082, 25.326888);
            MarkerOptions TriciclomarkerOpt = new MarkerOptions();
            TriciclomarkerOpt.SetPosition(Triciclolocation);
            TriciclomarkerOpt.SetTitle("Triciclo Art Shop");
            TriciclomarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(TriciclomarkerOpt);
                        
            CameraPosition.Builder builder = CameraPosition.InvokeBuilder();
            builder.Target(location);
            builder.Zoom(11);
            builder.Tilt(65);

            CameraPosition cameraPosition = builder.Build();
            CameraUpdate cameraUpdate = CameraUpdateFactory.NewCameraPosition(cameraPosition);
            map.MoveCamera(cameraUpdate);
        }

        public override void OnResume()
        {
            Init();
            BindSubscriptions();
            base.OnResume();
        }

        private void BindSubscriptions()
        {

        }

        public void DisposeSubscriptions()
        {            
            
        }

        public override void OnStop()
        {
            base.OnStop();
        }

        //https://github.com/xamarin/xamarin-android/issues/3057
        public override void OnDestroy()
        {
            this.mapFrag?.Dispose();
            this.mapFrag = null;
            GC.Collect(GC.MaxGeneration);
            base.OnDestroy();
        }
    }
}