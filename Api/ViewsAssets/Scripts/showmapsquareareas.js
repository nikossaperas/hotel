var map;

function LoadMap() {
    var mapProp = {
        center: new google.maps.LatLng(37.45009574428344, 25.377503731650467),
        zoom: 13,
    };
    map = new google.maps.Map(document.getElementById("googleMap"), mapProp);

    google.maps.event.addListenerOnce(map, 'idle', function () {
		MapLoaded();
    });
}

google.maps.event.addDomListener(window, 'load', LoadMap);

function MapLoaded() {

	$.ajax({
		url: "/GetMapSquaresAreasPolygons",
		cache: false,
		type: "get",
		datatype:"text",
		contentType: "application/json",
		async: true,
		success: function (result) {
			$.each(result, function (index, polygon) {
				AddPolygonToMap(polygon);
			});
		},
		error: function (error) {
		 
			console.log(error);
		}
	});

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
		//fillColor: "#00FFFFFF",
		strokeOpacity: 0.8,
		strokeWeight: 2,
		fillOpacity: 0.35,
	});

	mapPolygon.XY = [polygon.X,polygon.Y]; 

	google.maps.event.addListener(mapPolygon, 'click', function (event) {
		alert(this.XY[0] + "-" + this.XY[1]);
	}); 

	mapPolygon.setMap(map);
}