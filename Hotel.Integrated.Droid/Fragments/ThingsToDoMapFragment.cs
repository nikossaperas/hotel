using System;
using Android.Gms.Maps;
using Android.Gms.Maps.Model;
using Android.OS;
using Android.Views;
using Framework.Common;
using Resource = Hotel.Integrated.Droid.Resource;

namespace Hotel.Integrated.Droid.Fragments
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

            //Vardaris
            LatLng Vardarislocation = new LatLng(37.447201, 25.391077);
            MarkerOptions VardarismarkerOpt = new MarkerOptions();
            VardarismarkerOpt.SetPosition(Vardarislocation);
            VardarismarkerOpt.SetTitle("Vardaris");
            VardarismarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(VardarismarkerOpt);

            //Tsaf
            LatLng Tsaflocation = new LatLng(37.447258, 25.391016);
            MarkerOptions TsafmarkerOpt = new MarkerOptions();
            TsafmarkerOpt.SetPosition(Tsaflocation);
            TsafmarkerOpt.SetTitle("Tsaf");
            TsafmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(TsafmarkerOpt);

            //Seven
            LatLng Sevenlocation = new LatLng(37.447602, 25.391491);
            MarkerOptions SevenmarkerOpt = new MarkerOptions();
            SevenmarkerOpt.SetPosition(Sevenlocation);
            SevenmarkerOpt.SetTitle("Seven – Epta");
            SevenmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(SevenmarkerOpt);

            //M-eating
            LatLng Meatinglocation = new LatLng(37.445988, 25.329259);
            MarkerOptions MeatingmarkerOpt = new MarkerOptions();
            MeatingmarkerOpt.SetPosition(Meatinglocation);
            MeatingmarkerOpt.SetTitle("M-eating");
            MeatingmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(MeatingmarkerOpt);

            //Ma’ereio
            LatLng Maereiolocation = new LatLng(37.445940, 25.328646);
            MarkerOptions MaereiomarkerOpt = new MarkerOptions();
            MaereiomarkerOpt.SetPosition(Maereiolocation);
            MaereiomarkerOpt.SetTitle("Ma’ereio");
            MaereiomarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(MaereiomarkerOpt);

            //Appaloosa
            LatLng Appaloosalocation = new LatLng(37.446503, 25.329597);
            MarkerOptions AppaloosamarkerOpt = new MarkerOptions();
            AppaloosamarkerOpt.SetPosition(Appaloosalocation);
            AppaloosamarkerOpt.SetTitle("Appaloosa");
            AppaloosamarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(AppaloosamarkerOpt);

            //Alegro
            LatLng Alegrolocation = new LatLng(37.447337, 25.328485);
            MarkerOptions AlegromarkerOpt = new MarkerOptions();
            AlegromarkerOpt.SetPosition(Alegrolocation);
            AlegromarkerOpt.SetTitle("Alegro");
            AlegromarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(AlegromarkerOpt);

            //Limnios Tavern
            LatLng Limnioslocation = new LatLng(37.470111, 25.320647);
            MarkerOptions LimniosmarkerOpt = new MarkerOptions();
            LimniosmarkerOpt.SetPosition(Limnioslocation);
            LimniosmarkerOpt.SetTitle("Limnios Tavern");
            LimniosmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(LimniosmarkerOpt);

            //Agios Stefanos snack bar
            LatLng AgiosStefanoslocation = new LatLng(37.469872, 25.317678);
            MarkerOptions AgiosStefanosmarkerOpt = new MarkerOptions();
            AgiosStefanosmarkerOpt.SetPosition(AgiosStefanoslocation);
            AgiosStefanosmarkerOpt.SetTitle("Agios Stefanos snack bar");
            AgiosStefanosmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(AgiosStefanosmarkerOpt);

            //Obati
            LatLng Obatilocation = new LatLng(37.427586, 25.333433);
            MarkerOptions ObatimarkerOpt = new MarkerOptions();
            ObatimarkerOpt.SetPosition(Obatilocation);
            ObatimarkerOpt.SetTitle("Obati");
            ObatimarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(ObatimarkerOpt);

            //Oregano cook and grill
            LatLng Oreganolocation = new LatLng(37.448258, 25.335495);
            MarkerOptions OreganomarkerOpt = new MarkerOptions();
            OreganomarkerOpt.SetPosition(Oreganolocation);
            OreganomarkerOpt.SetTitle("Oregano cook and grill");
            OreganomarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(OreganomarkerOpt);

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

            //Anapolo
            LatLng Anapololocation = new LatLng(37.446795, 25.327655);
            MarkerOptions AnapolomarkerOpt = new MarkerOptions();
            AnapolomarkerOpt.SetPosition(Anapololocation);
            AnapolomarkerOpt.SetTitle("Anapolo");
            AnapolomarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(AnapolomarkerOpt);

            //Triciclo
            LatLng Triciclolocation = new LatLng(37.447082, 25.326888);
            MarkerOptions TriciclomarkerOpt = new MarkerOptions();
            TriciclomarkerOpt.SetPosition(Triciclolocation);
            TriciclomarkerOpt.SetTitle("Triciclo Art Shop");
            TriciclomarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(TriciclomarkerOpt);

            //Matsouka Sweet Shop
            LatLng Matsoukalocation = new LatLng(37.447742, 25.343274);
            MarkerOptions MatsoukamarkerOpt = new MarkerOptions();
            MatsoukamarkerOpt.SetPosition(Matsoukalocation);
            MatsoukamarkerOpt.SetTitle("Matsouka Sweet Shop");
            MatsoukamarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(MatsoukamarkerOpt);

            //Markaras Meat
            LatLng Markaraslocation = new LatLng(37.442548, 25.328938);
            MarkerOptions MarkarasmarkerOpt = new MarkerOptions();
            MarkarasmarkerOpt.SetPosition(Markaraslocation);
            MarkarasmarkerOpt.SetTitle("Markaras Meat");
            MarkarasmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(MarkarasmarkerOpt);

            //Delos Market
            LatLng DelosMarketlocation = new LatLng(37.447292, 25.343607);
            MarkerOptions DelosMarketmarkerOpt = new MarkerOptions();
            DelosMarketmarkerOpt.SetPosition(DelosMarketlocation);
            DelosMarketmarkerOpt.SetTitle("Delos Market");
            DelosMarketmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(DelosMarketmarkerOpt);

            //Beer Mikonu
            LatLng BeerMikonulocation = new LatLng(37.447326, 25.344202);
            MarkerOptions BeerMikonumarkerOpt = new MarkerOptions();
            BeerMikonumarkerOpt.SetPosition(BeerMikonulocation);
            BeerMikonumarkerOpt.SetTitle("Beer Mikonu");
            BeerMikonumarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(BeerMikonumarkerOpt);

            //Kipos Xidaki
            LatLng KiposXidakilocation = new LatLng(37.417552, 25.358707);
            MarkerOptions KiposXidakimarkerOpt = new MarkerOptions();
            KiposXidakimarkerOpt.SetPosition(KiposXidakilocation);
            KiposXidakimarkerOpt.SetTitle("Kipos Xidaki");
            KiposXidakimarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(KiposXidakimarkerOpt);

            //Mykonos Farmers
            LatLng MykonosFarmerslocation = new LatLng(37.419939, 25.333186);
            MarkerOptions MykonosFarmersmarkerOpt = new MarkerOptions();
            MykonosFarmersmarkerOpt.SetPosition(MykonosFarmerslocation);
            MykonosFarmersmarkerOpt.SetTitle("Mykonos Farmers");
            MykonosFarmersmarkerOpt.SetIcon(BitmapDescriptorFactory.DefaultMarker(BitmapDescriptorFactory.HueYellow));
            map.AddMarker(MykonosFarmersmarkerOpt);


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