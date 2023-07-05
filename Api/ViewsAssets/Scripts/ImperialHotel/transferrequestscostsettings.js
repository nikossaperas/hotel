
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
        window.location = "/ImperialHotel/HotelServicesAdministration/TransferReuqestsMonitor";
    });

    $("#SaveBtn").click(function () {
        SavePolygons();
    });

    $("#ClearBtn").click(function () {

        var confirmed = confirm("All areas will be deleted!");
        if (confirmed)
            ClearPolygons();
    });

    $("#MapAreasddl").change(function () {
        var selectedItemColor = $('#MapAreasddl :selected').attr("areacolor");
        if (selectedItemColor != null) {
            $("#MapAreasddlWrapper").css('background', selectedItemColor);
        }
        else {
            $("#MapAreasddlWrapper").css('background', '');
        }
    });

    $("#MapAreasAddl").change(function () {
        var selectedItemColor = $('#MapAreasAddl :selected').attr("areacolor");
        if (selectedItemColor != null) {
            $("#MapAreasAddlWrapper").css('background', selectedItemColor);
            SetMapAreasCost();
        }
        else {
            $("#MapAreasAddlWrapper").css('background', '');
        }
    });

    $("#MapAreasBddl").change(function () {
        var selectedItemColor = $('#MapAreasBddl :selected').attr("areacolor");
        if (selectedItemColor != null) {
            $("#MapAreasBddlWrapper").css('background', selectedItemColor);
            SetMapAreasCost();
        }
        else {
            $("#MapAreasBddlWrapper").css('background', '');
        }
    });

    $("#SaveCostBtn").click(function () {
        SaveMapAreasCost();
    });

    window.ConfigureMapSquareAreasHelpers = new Helpers();

    InitMapConfiguration();

});

function SetMapAreasCost() {

    var selectedItemColorA = $('#MapAreasAddl :selected').attr("areacolor");
    var selectedItemColorB = $('#MapAreasBddl :selected').attr("areacolor");

    if (selectedItemColorA != null && selectedItemColorB != null && selectedItemColorA != selectedItemColorB) {

        var areaA = $('#MapAreasAddl :selected').text();
        var areaB = $('#MapAreasBddl :selected').text();

        $.ajax({
            url: "/ImperialHotel/GetMapAreasCost?" + "areaA=" + areaA + "&areaB=" + areaB,
            cache: false,
            type: "get",
            beforeSend: function (request) {
                $("#GetCostLoading").show();
                request.setRequestHeader("PartnerToken", Cookies.get("PartnerToken"));
            },
            datatype: "text",
            contentType: "application/json",
            async: true,
            success: function (result) {
                $("#GetCostLoading").hide();
                if (result == null) {
                    $("#areasCost").val('');
                    window.ShowSnackBarAndHideAfter('Not Set',1000);
                }
                else {
                    $("#areasCost").val(result);
                }
            },
            error: function (error) {
                $("#GetCostLoading").hide();
                window.ShowSnackBar('An error occured - Please try again later');
                console.log(error);
            }
        });
    }
    else {
        $("#areasCost").val('');
    }
}

function SaveMapAreasCost() {

    var selectedItemColorA = $('#MapAreasAddl :selected').attr("areacolor");
    var selectedItemColorB = $('#MapAreasBddl :selected').attr("areacolor");

    if (selectedItemColorA != null && selectedItemColorB != null) {

        var areaA = $('#MapAreasAddl :selected').text();
        var areaB = $('#MapAreasBddl :selected').text();
        var cost = $("#areasCost").val();

        $.ajax({
            url: "/ImperialHotel/SaveMapAreasCosts",
            cache: false,
            type: "post",
            data: JSON.stringify({ From: areaA, To: areaB, Cost: cost }),
            beforeSend: function (request) {
                $("#SaveCostBtnLoading").show();
                request.setRequestHeader("PartnerToken", Cookies.get("PartnerToken"));
            },
            dataType: "text",
            contentType: "application/json",
            async: true,
            success: function (result) {
                $("#SaveCostBtnLoading").hide();
                window.ShowSnackBar('Map Areas Cost saved');
            },
            statusCode: {
                401: function () {
                    window.location = "/Reception/LogIn";
                }
            },
            error: function (error) {
                $("#SaveCostBtnLoading").hide();
                window.ShowSnackBar('An error occured - Please try again later');
                console.log(error);
            }
        });

    }
}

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
        url: "/ImperialHotel/HotelServicesCostEvaluation/GetMapSquaresAreasPolygons",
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
        url: "/ImperialHotel/HotelServicesCostEvaluation/SaveMapSquareAreasPolygons",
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

function ClearPolygons() {

    $.ajax({
        url: "/ImperialHotel/HotelServicesCostEvaluation/ClearMapSquaresAreasPolygons",
        cache: false,
        type: "get",
        beforeSend: function (request) {
            $("#ClearBtnLoading").show();
            request.setRequestHeader("PartnerToken", Cookies.get("PartnerToken"));
        },
        dataType: "text",
        contentType: "application/json",
        async: true,
        success: function (result) {
            $("#ClearBtnLoading").hide();
            GetMapSquaresAreasPolygons();
            if (Boolean(result) == true)
                window.ShowSnackBar('Map areas cleared');
            else
                window.ShowSnackBar('An error occured - Please try again later');
        },
        statusCode: {
            401: function () {
                window.location = "/Reception/LogIn";
            }
        },
        error: function (error) {
            $("#ClearBtnLoading").hide();
            window.ShowSnackBar('An error occured - Please try again later');
            console.log(error);
        }
    });

}
