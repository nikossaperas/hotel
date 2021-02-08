$(document).ready(function () {

	SetVisibilityBasedOnMobile();
	SetAndroidPlayStoreUrl();
	SetiOSAppStoreUrl();
});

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

function GetUniqueIdQueryStringParameter() {
	var result = window.location.search.replace('?UniqueId=','');
	return result;
}

function SetAndroidPlayStoreUrl() {

	try {
		var uniqueId = GetUniqueIdQueryStringParameter();
		if (uniqueId != null) {
			$(".onAndroidHref").attr("href", "https://play.google.com/store/apps/details?id=com.realtimemechanics.hotel.droid&referrer%3D"+uniqueId);
		}
	}
	catch (exception) {

	}
}

function SetiOSAppStoreUrl() {

	try {
		$('.oniOSHref').click(function() {

			var uniqueId = GetUniqueIdQueryStringParameter();
			if (uniqueId != null) {
				CopyTextToClipboard(uniqueId);
			}

			return true;
		});
	} catch (exception) {

	}
}

function CopyTextToClipboard(text) {

	try {
		//createTextArea
		var textArea = document.createElement('textArea');
		textArea.value = text;
		document.body.appendChild(textArea);
	
		//SelectText
		var range = document.createRange();
		range.selectNodeContents(textArea);
		var selection = window.getSelection();
		selection.removeAllRanges();
		selection.addRange(range);
		textArea.setSelectionRange(0, 999999);

		//copyToClipboard
		document.execCommand('copy');
		document.body.removeChild(textArea);

	} catch (exception) {

	}
}