$(document).ready(function () {

	window.ServicesMonitorHelpers = new Helpers();
	GetCustomTokenAndAuthorizeFirebase();
	StartFirebaeAuthorizationTimer();

	$("#backbutton").click(function () {
		window.location = "/ImperialHotel/Reception/Menu";
	});

	$(".btn-donotdisturbrequests").click(function () {
		window.location = "/ImperialHotel/HotelServicesAdministration/BasicServiceReuqestMonitor?requestType=DoNotDisturbRequests";
	});

	$(".btn-amenitiesrequests").click(function () {
		window.location = "/ImperialHotel/HotelServicesAdministration/BasicServiceReuqestMonitor?requestType=AmenitiesRequests";
	});

	$(".btn-earlycheckinrequests").click(function () {
		window.location = "/ImperialHotel/HotelServicesAdministration/BasicServiceReuqestMonitor?requestType=EarlyCheckInRequests";
	});

	$(".btn-latecheckoutrequests").click(function () {
		window.location = "/ImperialHotel/HotelServicesAdministration/BasicServiceReuqestMonitor?requestType=LateCheckOutRequests";
	});

	$(".btn-baggagerequests").click(function () {
		window.location = "/ImperialHotel/HotelServicesAdministration/BasicServiceReuqestMonitor?requestType=BaggageRequests";
	});

	$(".btn-winerequests").click(function () {
		window.location = "/ImperialHotel/HotelServicesAdministration/WineReuqestsMonitor";
	});

	$(".btn-transferrequests").click(function () {
		window.location = "/ImperialHotel/HotelServicesAdministration/TransferReuqestsMonitor";
	});

	$(".btn-breakfastrequests").click(function () {
		window.location = "/ImperialHotel/HotelServicesAdministration/BreakfastRequestsMonitor";
	});	
});

window.onbeforeunload = function () {
	try {
		Stop();
	}
	catch (exception) {
		console.error(exception);
	}
};

Helpers = function () {

	this.monitorLoadTime = Date.now();

	this.ListenersDictionary = new Object();

	this.GetMonitorLoadTime = function () {
		return this.monitorLoadTime;
	};

	this.GetListenersDictionary = function () {
		return this.ListenersDictionary;
	}

	this.SetListenersDictionary = function () {
		this.ListenersDictionary = new Object();
	}
};

function Init() {
	ClearFirebaseListeners();
	SetListenersDictionary();
	GetServicesCount();
	InitServicesListeners();
}

function Stop() {
	StopFirebaeAuthorizationTimer();
	ClearFirebaseListeners();
}

function StopFirebaeAuthorizationTimer() {
	try {
		clearInterval(window.FirebaseAuthInterval);
	}
	catch (excpetion) {
		console.error(exception);
	}
}

function SetListenersDictionary() {
	window.ServicesMonitorHelpers.SetListenersDictionary();
}

function ClearFirebaseListeners() {

	try {

		var listenersDictionary = window.ServicesMonitorHelpers.GetListenersDictionary();

		for (var requestType in listenersDictionary) {

			var listenersForRef = listenersDictionary[requestType];

			if (listenersForRef.length > 0) {

				var collectionRef = firebase.database().ref().child(requestType).orderByChild("RequestTime");

				for (var i = 0; i < listenersForRef.length; i++) {

					var listener = listenersForRef[i];
					if (i == 0) {
						collectionRef.off("child_added", listener);
					}
					else if (i == 1) {
						collectionRef.off("child_changed", listener);
					}
					else if (i == 2) {
						collectionRef.off("child_removed", listener);
					}
				}
			}			
		}
	}
	catch (exception) {
		console.error(exception);
	}
}

function StartFirebaeAuthorizationTimer() {
	window.FirebaseAuthInterval = setInterval(GetCustomTokenAndAuthorizeFirebase, 3000000);//Every 50 minutes - Firebase custom token expires every 1 hour
}

function GetServicesCount() {

	//Get Basic Service Requests
	GetPendingBasicServiceRequests("DoNotDisturbRequests");
	GetPendingBasicServiceRequests("AmenitiesRequests");
	GetPendingBasicServiceRequests("EarlyCheckInRequests");
	GetPendingBasicServiceRequests("LateCheckOutRequests");
	GetPendingBasicServiceRequests("BaggageRequests");

	//Get Non Basic Service Requests
	GetPendingBasicServiceRequests("BreakfastRequests");//Breakfast Request is NonBasicRequest but with BasicRequest Status 

	GetPendingNonBasicServiceRequests("TransferRequests");
	GetPendingNonBasicServiceRequests("WineRequests");
	GetPendingNonBasicServiceRequests("MealRequests");
}

function GetPendingBasicServiceRequests(requestType) {
	try {
		var collectionRef = firebase.database().ref().child(requestType).orderByChild("Status").startAt(0).endAt(1);
		collectionRef.once('value', (snapshot) => {
			if (snapshot.numChildren() > 0) {
				$("#" + requestType.toLowerCase()).addClass("badge");
			} else {
				$("#" + requestType.toLowerCase()).removeClass("badge");
			}
		});
	}
	catch (exception) {
		console.log(exception);
	}
}

function GetPendingNonBasicServiceRequests(requestType) {
	try {
		var collectionRef = firebase.database().ref().child(requestType).orderByChild("Status").equalTo(0);
		collectionRef.once('value', (snapshot) => {
			if (snapshot.numChildren() > 0) {
				$("#" + requestType.toLowerCase()).addClass("badge");
			} else {
				$("#" + requestType.toLowerCase()).removeClass("badge");
			}
		});
	}
	catch (exception) {
		console.log(exception);
	}
}

function InitServicesListeners() {

	//Init Listeners for Basic Service Requests
	InitServiceRequestsListener("DoNotDisturbRequests");
	InitServiceRequestsListener("AmenitiesRequests");
	InitServiceRequestsListener("EarlyCheckInRequests");
	InitServiceRequestsListener("LateCheckOutRequests");
	InitServiceRequestsListener("BaggageRequests");

	//Init Listeners for Non Basic Service Requests
	InitServiceRequestsListener("BreakfastRequests");
	InitServiceRequestsListener("TransferRequests");
	InitServiceRequestsListener("MealRequests");
	InitServiceRequestsListener("WineRequests");	
}

function IsBasicRequestType(requestType) {

	var basicServicesArray = ["DoNotDisturbRequests", "AmenitiesRequests", "BaggageRequests", "LateCheckOutRequests", "EarlyCheckInRequests"];
	var basicServicesArrayContainsRequestType = (basicServicesArray.indexOf(requestType) > -1);

	return basicServicesArrayContainsRequestType;
}

function InitServiceRequestsListener(requestType) {

	try {

		var collectionRef = firebase.database().ref().child(requestType).orderByChild("Status");

		var listenersArray = new Array();

		var childAddedListener = collectionRef.on("child_added", snapshot => {

			var requestType = snapshot.ref.path.pieces_[0];
			var isBasicRequestType = IsBasicRequestType(requestType);

			var requestTime = snapshot.child("RequestTime").val();
			var monitorLoadTime = window.ServicesMonitorHelpers.GetMonitorLoadTime();
			if (requestTime > monitorLoadTime) {
				if (isBasicRequestType) {
					GetPendingBasicServiceRequests(requestType);
				}
				else {
					GetPendingNonBasicServiceRequests(requestType);
				}
			}
		});

		listenersArray.push(childAddedListener);

		var childChangedListener = collectionRef.on("child_changed", snapshot => {

			var requestType = snapshot.ref.path.pieces_[0];
			var isBasicRequestType = IsBasicRequestType(requestType);

			if (isBasicRequestType) {
				GetPendingBasicServiceRequests(requestType);
			}
			else {
				GetPendingNonBasicServiceRequests(requestType);
			}
		});

		listenersArray.push(childChangedListener);

		var chlidRemovedListener = collectionRef.on("child_removed", snapshot => {

			var requestType = snapshot.ref.path.pieces_[0];
			var isBasicRequestType = IsBasicRequestType(requestType);

			if (isBasicRequestType) {
				GetPendingBasicServiceRequests(requestType);
			}
			else {
				GetPendingNonBasicServiceRequests(requestType);
			}
		});

		listenersArray.push(chlidRemovedListener);

		var listenersDictionary = window.ServicesMonitorHelpers.GetListenersDictionary();

		listenersDictionary[requestType] = listenersArray;
	}
	catch (exception) {
		console.log(exception);
	}
}

function GetCustomTokenAndAuthorizeFirebase() {

	$.ajax({
		url: "/ImperialHotel/HotelServicesAdministration/GetFirebaseCustomToken",
		cache: false,
		type: "get",
		contentType: "application/json",
		async: true,
		retryLimit : 10,
		success: function (result) {

			this.retryLimit = 10;

			if (window.FirebaseAuthRetryTimeout != null && window.FirebaseAuthRetryTimeout != undefined) {
				clearTimeout(window.FirebaseAuthRetryTimeout);
				window.FirebaseAuthRetryTimeout = null;
			}

			var customToken = result;
			FirebaseAuthorizeWithCustomToken(customToken);		
		},
		error: function (error) {
			console.log(error);

			//Retry the operation
			this.retryLimit--;
			if (this.retryLimit>0) {
			  window.FirebaseAuthRetryTimeout =	setTimeout(GetCustomTokenAndAuthorizeFirebase, 240000);//Repeat after 4 minutes
			}
		}
	});
}

function FirebaseAuthorizeWithCustomToken(customToken) {

	try {
		firebase.auth().signInWithCustomToken(customToken)
			.then((userCredential) => {
				// Signed in
				Init();
			})
			.catch((error) => {
				console.log(error.message);
			});
	}
	catch (exception) {
		console.error(exception);
	}
}