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
		StartRedirectCounter();
	}
	else if (platform === "iOS") {
		$(".onAndroid").hide();
		$(".oniOS").show();
		StartRedirectCounter();
	} else {
		$(".onAndroid").hide();
		$(".oniOS").hide();
		$(".onAndroid_oniOS").show();
		ShowPlatformSelectionMessage();
	}
}

function ShowPlatformSelectionMessage() {

	$(".platformredirectmessage").show();
}

function StartRedirectCounter() {

	$(".platformredirectcounter").show();
	$(".platformredirectcountertext").text('5');

	window.RedirectCounter = setInterval(RedirectCounter, 1000);	
}

function RedirectCounter() {

	var currerntCount = $(".platformredirectcountertext").text();
	var nextConut = parseInt(currerntCount, 10) - 1;
	if (nextConut > 0) {
		$(".platformredirectcountertext").text(nextConut);
	}
	else if(nextConut == 0) {

		$(".platformredirectcountertext").text(nextConut);

		window.clearInterval(window.RedirectCounter);

		var platform = GetMobileOperatingSystem();
		
		if (platform === "Android") {
			$(".onAndroidHref")[0].click();
		}
		else if (platform === "iOS") {
			CopyUniqueIdForiOSToClipboard();
			$(".oniOSHref")[0].click();
		}
	}
}

function GetUniqueIdQueryStringParameter() {
	var result = window.location.search.replace('?uniqueId=','');
	return result;
}

function SetAndroidPlayStoreUrl() {

	try {
		var uniqueId = GetUniqueIdQueryStringParameter();
		if (uniqueId != null) {
			$(".onAndroidHref").attr("href", "https://play.google.com/store/apps/details?id=com.realtimemechanics.hotel.droid&referrer="+uniqueId);
		}
	}
	catch (exception) {

	}
}

function SetiOSAppStoreUrl() {

	try {
		$('.oniOSHref').click(function() {
			CopyUniqueIdForiOSToClipboard();
			return true;
		});
	} catch (exception) {

	}
}

function CopyUniqueIdForiOSToClipboard() {

	try {
		var uniqueId = GetUniqueIdQueryStringParameter();
		if (uniqueId != null) {
			CopyTextToClipboard(uniqueId);
		}
	}
	catch (exception) {

	}
}

function CopyTextToClipboard(text) {

	if (!navigator.clipboard) 
	{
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
	else{
		try{

			navigator.clipboard.writeText(text)
				.then(() => {
					//console.log('Text copied to clipboard');
				})
				.catch(err => {
					//console.error('Failed to copy text: ', err);
				});			
		}
		catch(exception) {	
			
		}		
	}
}