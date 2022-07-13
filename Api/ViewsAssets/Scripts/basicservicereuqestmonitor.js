$(document).ready(function () {

    var serviceType = window.GetUrlParameter("serviceType");

    window.BasicServiceRequestsMonitorHelpers = new Helpers(serviceType);

    $("#monitorTitle").text(GetFormTitle(serviceType));

    Init();
});

window.onbeforeunload = function () {
    try {
        Stop();
    }
    catch (exception) {
        console.error(exception);
    }
};

Helpers = function (serviceType) {

    this.ServiceType = serviceType;

    this.FirebaseAuthorized = false;

    this.ListenersDictionary = new Object();

    this.GetServiceType = function() {
        return this.ServiceType;
    }

    this.GetListenersDictionary = function () {
        return this.ListenersDictionary;
    }

    this.SetListenersDictionary = function () {
        this.ListenersDictionary = new Object();
    }

    this.GetIsFirebaseAuthorized = function () {
        return this.FirebaseAuthorized;
    };

    this.SetIsFirebaseAuthorized = function (firebaseAuthorized) {
        this.FirebaseAuthorized = firebaseAuthorized;
    };
}

function Stop() {
    StopFirebaeAuthorizationTimer();
    ClearFirebaseListeners();
}

function ClearFirebaseListeners() {

    try {

        var listenersDictionary = window.BasicServiceRequestsMonitorHelpers.GetListenersDictionary();

        for (var collectionRef in listenersDictionary) {

            var listenersForRef = listenersDictionary[collectionRef];

            for (var i = 0; i < listenersForRef.length; i++) {

                var listener = listenersForRef[i];
                collectionRef.off(listener);
            }
        }
    }
    catch (exception) {
        console.error(exception);
    }
}

function SetListenersDictionary() {
    window.BasicServiceRequestsMonitorHelpers.SetListenersDictionary();
}

function StartFirebaeAuthorizationTimer() {
    window.FirebaseAuthInterval = setInterval(GetCustomTokenAndAuthorizeFirebase, 3000000);//Every 50 minutes - Firebase custom token expires every 1 hour
}

function StopFirebaeAuthorizationTimer() {
    try {
        clearInterval(window.FirebaseAuthInterval);
    }
    catch (excpetion) {
        console.error(exception);
    }
}

function GetFormTitle(serviceType) {

    if (serviceType == 'DoNotDisturbRequests')
        return "Do not Disturb Requests";
    else return '';//TODO add the rest!
}

function Init() {

    $("#spinner").show();

    ClearFirebaseListeners();
    SetListenersDictionary();

    if (!window.BasicServiceRequestsMonitorHelpers.GetIsFirebaseAuthorized())
        GetCustomTokenAndAuthorizeFirebase();

    SetFirebaseListenerForAuthorizationStateChange();
    StartFirebaeAuthorizationTimer();
    GetServicesCount();
    InitServicesListeners();
}

function GetServicesCount() {
    var serviceType = window.BasicServiceRequestsMonitorHelpers.GetServiceType();
    GetPendingBasicServiceRequests(serviceType);
}

function InitServicesListeners() {
    var serviceType = window.BasicServiceRequestsMonitorHelpers.GetServiceType();
    //InitServiceRequestsListener(serviceType);   
}

function GetPendingBasicServiceRequests(requestType) {
    try {
        var collectionRef = firebase.database().ref().child(requestType).orderByChild("Status").startAt(0).endAt(1);
        collectionRef.once('value', (snapshot) => {

            $("#spinner").hide();

            if (snapshot.numChildren() == 0) {
                window.ShowSnackBar('No Pending Service Requests');
            }
        });
    }
    catch (exception) {
        console.log(exception);
    }     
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

        listenersDictionary[collectionRef] = listenersArray;
    }
    catch (exception) {
        console.log(exception);
    }
}

function GetCustomTokenAndAuthorizeFirebase() {

    $.ajax({
        url: "/HotelServicesAdministration/GetFirebaseCustomToken",
        cache: false,
        type: "get",
        contentType: "application/json",
        async: false,
        retryLimit: 10,
        success: function (result) {
            var customToken = result;
            FirebaseAuthorizeWithCustomToken(customToken);
        },
        error: function (error) {
            console.log(error);
        }
    });

}

function SetFirebaseListenerForAuthorizationStateChange() {

    try {
        firebase.auth().onAuthStateChanged(function (user) {
            if (user) {
                //User is signed in.
                window.BasicServiceRequestsMonitorHelpers.SetIsFirebaseAuthorized(true);
            } else {
                //No user is signed in.
                window.BasicServiceRequestsMonitorHelpers.SetIsFirebaseAuthorized(false);
            }
        });
    }
    catch (exception) {
        console.error(exception);
    }
}

function FirebaseAuthorizeWithCustomToken(customToken) {

    try {
        firebase.auth().signInWithCustomToken(customToken)
            .then((userCredential) => {
                // Signed in
                window.BasicServiceRequestsMonitorHelpers.SetIsFirebaseAuthorized(true);
            })
            .catch((error) => {
                console.log(error.message);
            });
    }
    catch (exception) {
        console.error(exception);
    }
}