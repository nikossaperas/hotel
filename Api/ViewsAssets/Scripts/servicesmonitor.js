$(document).ready(function () {
	
	window.ServicesMonitorHelpers = new Helpers();
	FirebaseAuthorize();
	GetServicesCount();
	InitServicesListeners();
});

Helpers = function() 
{
	this.monitorLoadTime = Date.now();
	this.GetMonitorLoadTime = function()
	{
		return this.monitorLoadTime;
	};
};

function FirebaseAuthorize() {

	try {
	    var result = firebase.auth().signInWithEmailAndPassword("nikossaperas@gmail.com","p@$$w0rdn");
	    result.catch(function(error) {
		    console.log(error.message);
	    });
	}
	catch (exception)
	{
		console.error(exception);
	}
}

function GetServicesCount() {

	//Get Basic Service Requests
	GetPendingBasicServiceRequests("DoNotDisturbRequests");
	GetPendingBasicServiceRequests("BaggageRequests");
	GetPendingBasicServiceRequests("AmenitiesRequests");
	GetPendingBasicServiceRequests("LateCheckOutRequests");
	GetPendingBasicServiceRequests("EarlyCheckInRequests");
	GetPendingBasicServiceRequests("EarlyCheckInRequests");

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
	catch (exception)
	{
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
	catch (exception)
	{
		console.log(exception);
	}
}

function InitServicesListeners() {
	InitBasicServiceRequestsListener("DoNotDisturbRequests");
}

function InitBasicServiceRequestsListener(requestType) {

	try {
		var collectionRef = firebase.database().ref().child(requestType).orderByChild("Status");
		
		collectionRef.RequestType = requestType;

		collectionRef.on("child_added", snapshot => {
		
			var requestTime = snapshot.child("RequestTime");
			var monitorLoadTime = window.ServicesMonitorHelpers.GetMonitorLoadTime();
			if (requestTime > monitorLoadTime) {
				GetPendingBasicServiceRequests(snpashot.collectionRef.RequestType);
			}
		});
	}
	catch (exception) {
			console.log(exception);
	}
}
