
$(document).ready(function () {

    $("#tabs").tabs({
        active: 0,
        activate: function (event, ui) {

            var currentTabIndex = ui.newTab.index();
            if (currentTabIndex == 0) {
                InitMapConfiguration();
            }
        }

    });

    $("#backbutton").click(function () {
        window.location = "/HotelServicesAdministration/TransferReuqestsMonitor";
    });

    $("#SaveBtn").click(function () {
        SavePolygons();
    });

    $("#MapAreasddl").change(function () {
        var selectedItemColor = $('#MapAreasddl :selected').attr("areacolor");
        if (selectedItemColor != null) {
            $("#MapAreasddl").css('color', selectedItemColor);
            $("#MapAreasddlWrapper").css('background', selectedItemColor);
        }
        else {
            $("#MapAreasddl").css('color', '');
            $("#MapAreasddlWrapper").css('background', '');
        }
    });

    window.ConfigureMapSquareAreasHelpers = new Helpers();

    InitMapConfiguration();

});

function InitMapConfiguration() {
    LoadMap();
}

Helpers = function () {

    this.Map = null;
    this.Polygons = null;
    this.MapPolygons = null;

    this.GetPolygonForXY = function (x, y) {

        var matchedPolygon = null;

        $.each(this.Polygons, function (index, polygon) {
            if (polygon.X == x && polygon.Y == y) {
                matchedPolygon = polygon;
            }
        });

        return matchedPolygon;
    };
}

function LoadMap() {
    var mapProp = {
        center: new google.maps.LatLng(37.45009574428344, 25.377503731650467),
        zoom: 12,
    };

    window.ConfigureMapSquareAreasHelpers.Map = new google.maps.Map(document.getElementById("googleMap"), mapProp);

    google.maps.event.addListenerOnce(window.ConfigureMapSquareAreasHelpers.Map, 'idle', function () {
        MapLoaded();
    });
}

function MapLoaded() {
    GetMapSquaresAreasPolygons();
}

function GetMapSquaresAreasPolygons() {

    $.ajax({
        url: "/GetMapSquaresAreasPolygons",
        cache: false,
        type: "get",
        datatype: "text",
        contentType: "application/json",
        async: true,
        success: function (result) {

            window.ConfigureMapSquareAreasHelpers.Polygons = result;

            RemoveAllPolygonsFromMap();

            AddAllPolygonsOnMap();
        },
        error: function (error) {
            console.log(error);
        }
    });

}

function AddAllPolygonsOnMap() {

    if (window.ConfigureMapSquareAreasHelpers.Polygons == null)
        return;

    $.each(window.ConfigureMapSquareAreasHelpers.Polygons, function (index, polygon) {
        AddPolygonToMap(polygon);
    });
}

function RemoveAllPolygonsFromMap() {

    if (window.ConfigureMapSquareAreasHelpers.MapPolygons == null) {
        window.ConfigureMapSquareAreasHelpers.MapPolygons = [];
        return;
    }

    $.each(window.ConfigureMapSquareAreasHelpers.MapPolygons, function (index, mapPolygon) {
        mapPolygon.setMap(null);
    });

    window.ConfigureMapSquareAreasHelpers.MapPolygons = [];
}

function AddPolygonToMap(polygon) {

    var polygonCoordinates = [];

    polygonCoordinates.push({ lat: polygon.TopLeftCornerLat, lng: polygon.TopLeftCornerLng });
    polygonCoordinates.push({ lat: polygon.TopRightCornerLat, lng: polygon.TopRightCornerLng });
    polygonCoordinates.push({ lat: polygon.BottomRightCornerLat, lng: polygon.BottomRightCornerLng });
    polygonCoordinates.push({ lat: polygon.BottomLeftCornerLat, lng: polygon.BottomLeftCornerLng });
    polygonCoordinates.push({ lat: polygon.TopLeftCornerLat, lng: polygon.TopLeftCornerLng });

    //https://developers.google.com/maps/documentation/javascript/examples/polygon-simple 
    var mapPolygon = new google.maps.Polygon({
        paths: polygonCoordinates,
        strokeColor: "#000000",
        strokeOpacity: 0.5,
        strokeWeight: 1,
        fillOpacity: 0.35,
    });

    if (polygon.Color != null)
        mapPolygon.setOptions({ fillColor: polygon.Color });

    mapPolygon.XY = [polygon.X, polygon.Y];

    google.maps.event.addListener(mapPolygon, 'click', function (event) {

        var selectedAreaColor = GetSelectedAreaColor();

        if (selectedAreaColor != null && selectedAreaColor != '') {

            mapPolygon.setOptions({ fillColor: selectedAreaColor });

            var x = this.XY[0];
            var y = this.XY[1];

            var polygon = window.ConfigureMapSquareAreasHelpers.GetPolygonForXY(x, y);
            polygon.Color = GetSelectedAreaColor();
            polygon.Area = GetSelectedAreaName();
        }

    });

    mapPolygon.setMap(window.ConfigureMapSquareAreasHelpers.Map);

    window.ConfigureMapSquareAreasHelpers.MapPolygons.push(mapPolygon);
}

function GetSelectedAreaColor() {
    var selectedItemColor = $('#MapAreasddl :selected').attr("areacolor");
    return selectedItemColor;
}

function GetSelectedAreaName() {
    var selectedItemAreaName = $('#MapAreasddl :selected').text();
    return selectedItemAreaName;
}

function SavePolygons() {

    $.ajax({
        url: "/SaveMapSquareAreasPolygons",
        cache: false,
        type: "post",
        data: JSON.stringify(window.ConfigureMapSquareAreasHelpers.Polygons),
        beforeSend: function (request) {
            $("#SaveBtnLoading").show();
            request.setRequestHeader("PartnerToken", Cookies.get("PartnerToken"));
        },
        dataType: "text",
        contentType: "application/json",
        async: true,
        success: function (result) {
            $("#SaveBtnLoading").hide();
            GetMapSquaresAreasPolygons();
            window.ShowSnackBar('Map configuration saved');
        },
        statusCode: {
            401: function () {
                window.location = "/Reception/LogIn";
            }
        },
        error: function (error) {
            $("#SaveBtnLoading").hide();
            window.ShowSnackBar('An error occured - Please try again later');
            console.log(error);
        }
    });

}