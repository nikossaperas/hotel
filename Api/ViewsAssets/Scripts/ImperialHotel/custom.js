$(document).ready(function () {

	SetVisibilityBasedOnMobile();

});

//https://stackoverflow.com/questions/32570067/how-to-detect-whether-browser-is-ios-android-or-desktop-using-jquery
function GetMobileOperatingSystem() {
	var userAgent = navigator.userAgent || navigator.vendor || window.opera;

	if (userAgent.match(/iPad/i) || userAgent.match(/iPhone/i) || userAgent.match(/iPod/i)) {
		return 'iOS';
	}
	else if (userAgent.match(/Android/i)) {
		return 'Android';
	}
	else {
		return 'unknown';
	}
}

function GetCurrentSize() {
	if ($("#xs").is(":visible")) {
		return "xs";
	}
	else if ($("#sm").is(":visible")) {
		return "sm";
	}
	else if ($("#md").is(":visible")) {
		return "md";
	}
	else if ($("#lg").is(":visible")) {
		return "lg";
	}
	else if ($("#xl").is(":visible")) {
		return "xl";
	} else {
		return null;
	}
}

function SetVisibilityBasedOnMobile() {

	var platform = GetMobileOperatingSystem();

	if (platform === "Android") {
		$(".onAndroid").show();
		$(".oniOS").hide();
	}
	else if (platform === "iOS") {
		$(".onAndroid").hide();
		$(".oniOS").show();
	} else {
		$(".onAndroid").hide();
		$(".oniOS").hide();
		$(".onAndroid_oniOS").show();
	}
}