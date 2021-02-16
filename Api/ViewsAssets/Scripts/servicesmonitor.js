$(document).ready(function () {

	window.ServicesMonitorHelpers = new Helpers();
	FirebaseAuthorize();
	GetServicesCount();
	InitServicesListeners();
});

Helpers = function () {
	this.monitorLoadTime = Date.now();
	this.GetMonitorLoadTime = function () {
		return this.monitorLoadTime;
	};
};

function FirebaseAuthorize() {

	try {
		var result = firebase.auth().signInWithEmailAndPassword("nikossaperas@gmail.com", "p@$$w0rdn");
		result.catch(function (error) {
			console.log(error.message);
		});
	}
	catch (exception) {
		console.error(exception);
	}
}

function GetServicesCount() {

	//Get Basic Service Requests
	GetPendingBasicServiceRequests("DoNotDisturbRequests");
	GetPendingBasicServiceRequests("AmenitiesRequests");
	GetPendingBasicServiceRequests("EarlyCheckInRequests");
	GetPendingBasicServiceRequests("LateCheckOutRequests");
	GetPendingBasicServiceRequests("BaggageRequests");
	
	//Get Non Basic Service Requests
	GetPendingNonBasicServiceRequests("TransferRequests");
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
	InitServiceRequestsListener("MealRequests");
	InitServiceRequestsListener("TransferRequests");
}

function IsBasicRequestType(requestType) {
	
	var basicServicesArray = ["DoNotDisturbRequests", "AmenitiesRequests", "BaggageRequests", "LateCheckOutRequests", "EarlyCheckInRequests"];
    var basicServicesArrayContainsRequestType = (basicServicesArray.indexOf(requestType) > -1);
	
	return basicServicesArrayContainsRequestType;
}

function InitServiceRequestsListener(requestType) {

	try {

		var collectionRef = firebase.database().ref().child(requestType).orderByChild("Status");
		
		collectionRef.on("child_added", snapshot => {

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

		collectionRef.on("child_changed", snapshot => {
			
			var requestType = snapshot.ref.path.pieces_[0];
			var isBasicRequestType = IsBasicRequestType(requestType);

			if (isBasicRequestType) {				
				GetPendingBasicServiceRequests(requestType);
			}
			else {
				GetPendingNonBasicServiceRequests(requestType);
			}
		});

		collectionRef.on("child_removed", snapshot => {

			var requestType = snapshot.ref.path.pieces_[0];
			var isBasicRequestType = IsBasicRequestType(requestType);

			if (isBasicRequestType) {
				GetPendingBasicServiceRequests(requestType);
			}
			else {
				GetPendingNonBasicServiceRequests(requestType);
			}
		});
	}
	catch (exception) {
		console.log(exception);
	}
}
