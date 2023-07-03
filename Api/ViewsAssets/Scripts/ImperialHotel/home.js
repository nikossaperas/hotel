$(document).ready(function () {

	try {
		LogoImageFixOnSafari();
	}
	catch (er) {

	}

	//Maps
	try {
		SetUpMap();
	}
	catch (error) {
		console.log(error);
    }

	//Smart Hotel Vimeo Video triger
	$('.vimeovideo').magnificPopup({
		items: [
			{
				src: $('.vimeovideo').attr('href'),
				type: 'iframe' // this overrides default type
			}],
		gallery: {
			enabled: false
		},
		type: 'image'
	});

	//Start video
	try {
		$('.vimeovideo').click();
	}
	catch (ex) {

	}
});

function SetUpMap() {

	// Map Initial Location
	var initLatitude = 37.45922974344658;
	var initLongitude = 25.4006486404708;

	var mapOptions = {
		center: new google.maps.LatLng(initLatitude, initLongitude),
		zoom: 12,
		mapTypeId: google.maps.MapTypeId.ROADMAP
	};

	var map = new google.maps.Map($("#googlemaps")[0], mapOptions);
 
	var location = new google.maps.LatLng(initLatitude, initLongitude);
	new google.maps.Marker({
		position: location,
		map: map
	});

}

function LogoImageFixOnSafari() {
	//if Safari Check
	var isSafari = /constructor/i.test(window.HTMLElement) || (function (p) { return p.toString() === "[object SafariRemoteNotification]"; })(!window['safari'] || (typeof safari !== 'undefined' && window['safari'].pushNotification));
	if (isSafari) {
		//If the style attribute changes on the template image, create a clone with a new Id and style and append it to the parent
		var centerLogoTemplateImage = document.getElementById('center_logo_template_image');

		var observer = new MutationObserver(function (mutations) {

			//When the Style changes:
			var $parent = $("#center_logo_image_wrapper");
			$("#center_logo_image").remove();

			var myclone = $("#center_logo_template_image").clone();
			//TODO: Change the width-height below and the position to absolute
			myclone.attr('style', "width:0px!important; height:0px!important");
			myclone.attr('id', "center_logo_image");

			myclone.appendTo($parent);
		});

		observer.observe(centerLogoTemplateImage, {
			attributes: true,
			attributeFilter: ['style']
		});
	}
}