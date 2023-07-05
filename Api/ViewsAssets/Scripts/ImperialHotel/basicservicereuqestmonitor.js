$(document).ready(function () {

    $("#BasicServiceRequestsMonitorForm").on("submit", function (event) { event.preventDefault() });

    var requestType = window.GetUrlParameter("requestType");

    window.BasicServiceRequestsMonitorHelpers = new Helpers(requestType);

    $("#backbutton").click(function () {
        window.location = "/ImperialHotel/HotelServicesAdministration/ServicesMonitor";
    });

    $("#modeselectbutton").on('click', function (event) {

        if (window.BasicServiceRequestsMonitorHelpers.GetIsInDetailsMode()) {
            window.BasicServiceRequestsMonitorHelpers.SetIsInDetailsMode(false);
            $("#modeselectbutton").removeClass('roundbutton-selected'); 
        }
        else {
            window.BasicServiceRequestsMonitorHelpers.SetIsInDetailsMode(true);
            $("#modeselectbutton").addClass('roundbutton-selected'); 
        }

        Init();

    });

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

Helpers = function (requestType) {

    this.InDetailsMode = false;

    this.GetIsInDetailsMode = function () {
        return this.InDetailsMode;
    }

    this.SetIsInDetailsMode = function (inDetailsMode) {
        this.InDetailsMode = inDetailsMode;
    }

    this.RequestType = requestType;

    this.FirebaseAuthorized = false;

    this.ListenersDictionary = new Object();

    this.GetInDetailsMode = function () {
        return this.InDetailsMode;
    }

    this.SetInDetaisMode = function (inDetailsMode) {
        this.InDetailsMode = inDetailsMode;
    }

    this.GetRequestType = function () {
        return this.RequestType;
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

ServiceRequest = function (value, key) {

    this.RequestType = window.BasicServiceRequestsMonitorHelpers.GetRequestType();

    this.Key = key;
    this.Id = value.Id;

    this.RoomNumber = value.RoomNumber;
    this.RoomNumberDisplayText = GetRoomNumberDisplayText(this.RoomNumber);
    function GetRoomNumberDisplayText(roomNumber) {
        return "Room Number:" + roomNumber;
    }

    this.RequestDataOne = GetRequestDataOne(this.RequestType, value);
    function GetRequestDataOne(requestType, value) {
        if (requestType == "DoNotDisturbRequests")
            return "Do not disturb until:" + value.ActionData;
        else if (requestType == "AmenitiesRequests")
            return "Amenities:" + value.ActionData;
        else if (requestType == "EarlyCheckInRequests")
            return "At:" + value.ActionData;
        else if (requestType == "LateCheckOutRequests")
            return "At:" + value.ActionData;
        else if (requestType == "BaggageRequests")
            return value.ActionData;
        else
            return "";      
    }

    this.RequestDataTwo = GetRequestDataTwo(this.RequestType, value);
    function GetRequestDataTwo(requestType, value) {
        return " ";
    }

    this.ImageFileName = GetImageFileName(this.RequestType);
    function GetImageFileName(requestType) {
        if (requestType == "DoNotDisturbRequests")
            return "ic_menu_do_not_disturb.svg";
        else if (requestType == "AmenitiesRequests")
            return "ic_menu_amenities.svg";
        else if (requestType == "EarlyCheckInRequests")
            return "ic_menu_early_check_in.svg";
        else if (requestType == "LateCheckOutRequests")
            return "ic_menu_late_check_out.svg";
        else if (requestType == "BaggageRequests")
            return "ic_menu_baggage_request.svg";
        else
            return "";
    }

    this.PaymentMethod = value.PaymentMethod;
    this.PaymentMethodDisplayText = GetPaymentMethodDisplayText(value.PaymentMethod);
    function GetPaymentMethodDisplayText(paymentMethod) {
        return "";
    }

    this.Total = value.Total;
    this.TotalDisplayText = " ";

    this.RequestTypeDisplayText = GetRequestTypeDisplayText(this.RequestType);
    function GetRequestTypeDisplayText(requestType) {
        if (requestType == "DoNotDisturbRequests")
            return "Do Not Disturb Request";
        else if (requestType == "AmenitiesRequests")
            return "Amenities Request";
        else if (requestType == "EarlyCheckInRequests")
            return "Early CheckIn Request";
        else if (requestType == "LateCheckOutRequests")
            return "Late CheckOut Request";
        else if (requestType == "BaggageRequests")
            return "Baggage Request";
        else
            return "";
    }

    this.Status = value.Status;
    this.StatusDisplayText = GetStatusDisplayText(this.RequestType, value.Status);
    function GetStatusDisplayText(requestType, status) {
        if (status == 0)
            return "Received";
        else if (status == 1)
            return "Pending"
        else if (status == 2)
            return "Uncompleted (Canceled)";
        else if (status == 3)
            return "System Canceled";
        else if (status == 4)
            return "Declined";
        else if (status == 5)
            return "Accepted";
        return "";
    }

    this.RequestTime = value.RequestTime;
    this.RequestTimeDisplayText = GetRequestTimeDisplayText(value.RequestTime);
    function GetRequestTimeDisplayText(requestTime) {

        var date = new Date(requestTime);

        var d = date.getDate();
        var m = date.getMonth() + 1; //Month from 0 to 11
        var y = date.getFullYear();

        var hours = date.getHours();
        var minutes = String(date.getMinutes()).padStart(2, '0');

        return 'Requested On:' + (d <= 9 ? '0' + d : d) + '-' + (m <= 9 ? '0' + m : m) + '-' + '' + y + ' ' + hours + ':' + minutes;
    }
}

function Stop() {
    StopFirebaeAuthorizationTimer();
    ClearFirebaseListeners();
}

function ClearFirebaseListeners() {

    try {

        var listenersDictionary = window.BasicServiceRequestsMonitorHelpers.GetListenersDictionary();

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

function Init() {

    $("#spinner").show();

    EmptyRequestedServices();

    ClearFirebaseListeners();
    SetListenersDictionary();

    if (!window.BasicServiceRequestsMonitorHelpers.GetIsFirebaseAuthorized())
        GetCustomTokenAndAuthorizeFirebase();

    SetFirebaseListenerForAuthorizationStateChange();

    StopFirebaeAuthorizationTimer();
    StartFirebaeAuthorizationTimer();

    GetServicesCount();
    InitServicesListeners();
}

function EmptyRequestedServices() {
    $("#ServicesTable").empty();
}

function GetServicesCount() {
    var requestType = window.BasicServiceRequestsMonitorHelpers.GetRequestType();

    var isInDetailsMode = window.BasicServiceRequestsMonitorHelpers.GetInDetailsMode();
    if (isInDetailsMode) {
        GetAllBasicServiceRequests(requestType);
    }
    else {
        GetPendingBasicServiceRequests(requestType);
    }    
}

function InitServicesListeners() {
    var requestType = window.BasicServiceRequestsMonitorHelpers.GetRequestType();
    InitServiceRequestsListener(requestType);
}

function GetAllBasicServiceRequests(requestType) {
    try {
        var collectionRef = firebase.database().ref().child(requestType).orderByChild("RequestTime");
        collectionRef.once('value', (snapshot) => {

            $("#spinner").hide();

            if (snapshot.numChildren() == 0) {
                window.ShowSnackBar('No Service Requests');
            }
        });
    }
    catch (exception) {
        console.log(exception);
    }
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

        var collectionRef = firebase.database().ref().child(requestType).orderByChild("RequestTime");

        var listenersArray = new Array();

        var childAddedListener = collectionRef.on("child_added", snapshot => {
            HandleBasicServiceRequestAdded(new ServiceRequest(snapshot.val(), snapshot.key));
        });

        listenersArray.push(childAddedListener);

        var childChangedListener = collectionRef.on("child_changed", snapshot => {
            HandleBasicServiceRequestChanged(new ServiceRequest(snapshot.val(), snapshot.key));
        });

        listenersArray.push(childChangedListener);

        var chlidRemovedListener = collectionRef.on("child_removed", snapshot => {
            HandleBasicServiceRequestRemoved(new ServiceRequest(snapshot.val(), snapshot.key));
        });

        listenersArray.push(chlidRemovedListener);

        var listenersDictionary = window.BasicServiceRequestsMonitorHelpers.GetListenersDictionary();

        listenersDictionary[requestType] = listenersArray;
    }
    catch (exception) {
        console.log(exception);
    }
}

function HandleBasicServiceRequestRemoved(serviceRequest) {
    $('#tablerowwrapper-' + serviceRequest.Id).remove();
}

function HandleBasicServiceRequestChanged(serviceRequest) {

    var isInDetailsMode = window.BasicServiceRequestsMonitorHelpers.GetInDetailsMode();
    if (isInDetailsMode) {
        var updateTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"><div class="tablerow"><div class="tablecellone"><div class="tablecellwrapper"><div class="displayitem"> <img src="../../Images/ImperialHotel/ServiceIcons/${ImageFileName}" alt="" width="50" height="50"></div><div class="displayitem displayitembold">${TotalDisplayText}</div><div class="displayitem displayitembold">${PaymentMethodDisplayText}</div><div class="displayitem">${StatusDisplayText}</div></div></div><div class="tablecelltwo"><div class="tablecellwrapper"><div class="displayitem displayitembold">${RequestTypeDisplayText}</div><div class="displayitem">${RoomNumberDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div><div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div></div></div></div></div>' };
        $('#tablerowwrapper-' + serviceRequest.Id).json2html(JSON.stringify(serviceRequest), updateTemplate, { method: "replace" });
    }
    else {
        //Remove when Accepted 5 or Declined 4 or UserCanceled 2 or SystemCanceled 3
        if (serviceRequest.Status == 5 || serviceRequest.Status == 4 || serviceRequest.Status == 2 || serviceRequest.Status == 3)
            $('#tablerowwrapper-' + serviceRequest.Id).remove();
        else if (serviceRequest.Status == 1) { //Update on Keep 1 
            var updateTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"> <div class="tablerow"> <div class="tablecellone"> <div class="tablecellwrapper"> <div class="displayitem"> <img src="../../Images/ImperialHotel/ServiceIcons/${ImageFileName}" alt="" width="50" height="50"> </div> <div class="displayitem displayitembold">${TotalDisplayText}</div> <div class="displayitem displayitembold">${PaymentMethodDisplayText}</div> <div class="displayitem">${StatusDisplayText}</div> </div> </div> <div class="tablecelltwo"> <div class="tablecellwrapper"> <div class="displayitem displayitembold">${RequestTypeDisplayText}</div> <div class="displayitem">${RoomNumberDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div> <div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div> <div class="buttons"> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btnignore-${Id}" key="${Key}" class="displayitembutton btnignore">Ignore</button> <div class="buttonwrapper buttonoverlay"> <div id="spinnerignore-${Id}" style="display:none;text-align:center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btndecline-${Id}" key="${Key}" class="displayitembutton btndecline">Decline</button> <div class="buttonwrapper buttonoverlay"> <div id="spinnerdecline-${Id}" style="display: none; text-align: center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btnaccept-${Id}" key="${Key}" class="displayitembutton btnaccept">Accept</button> <div class="buttonwrapper buttonoverlay"> <div id="spinneraccept-${Id}" style="display: none;text-align: center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> </div> </div> </div> </div> </div>' };
            $('#tablerowwrapper-' + serviceRequest.Id).json2html(JSON.stringify(serviceRequest), updateTemplate, { method: "replace" });
        }

        BindButtonClickEvents();
    }
}

function HandleBasicServiceRequestAdded(serviceRequest) {
    var isInDetailsMode = window.BasicServiceRequestsMonitorHelpers.GetInDetailsMode();
    if (isInDetailsMode) {
            let addTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"><div class="tablerow"><div class="tablecellone"><div class="tablecellwrapper"><div class="displayitem"> <img src="../../Images/ImperialHotel/ServiceIcons/${ImageFileName}" alt="" width="50" height="50"></div><div class="displayitem displayitembold">${TotalDisplayText}</div><div class="displayitem displayitembold">${PaymentMethodDisplayText}</div><div class="displayitem">${StatusDisplayText}</div></div></div><div class="tablecelltwo"><div class="tablecellwrapper"><div class="displayitem displayitembold">${RequestTypeDisplayText}</div><div class="displayitem">${RoomNumberDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div><div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div></div></div></div></div>' };
            $('#ServicesTable').json2html(JSON.stringify(serviceRequest), addTemplate, { method: "prepend" });
    }
    else {
        //Received or Keep status
        if (serviceRequest.Status == 0 || serviceRequest.Status == 1) {
            let addTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"> <div class="tablerow"> <div class="tablecellone"> <div class="tablecellwrapper"> <div class="displayitem"> <img src="../../Images/ImperialHotel/ServiceIcons/${ImageFileName}" alt="" width="50" height="50"> </div> <div class="displayitem displayitembold">${TotalDisplayText}</div> <div class="displayitem displayitembold">${PaymentMethodDisplayText}</div> <div class="displayitem">${StatusDisplayText}</div> </div> </div> <div class="tablecelltwo"> <div class="tablecellwrapper"> <div class="displayitem displayitembold">${RequestTypeDisplayText}</div> <div class="displayitem">${RoomNumberDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div> <div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div> <div class="buttons"> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btnignore-${Id}" key="${Key}" class="displayitembutton btnignore">Ignore</button> <div class="buttonwrapper buttonoverlay"> <div id="spinnerignore-${Id}" style="display:none;text-align:center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btndecline-${Id}" key="${Key}" class="displayitembutton btndecline">Decline</button> <div class="buttonwrapper buttonoverlay"> <div id="spinnerdecline-${Id}" style="display: none; text-align: center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btnaccept-${Id}" key="${Key}" class="displayitembutton btnaccept">Accept</button> <div class="buttonwrapper buttonoverlay"> <div id="spinneraccept-${Id}" style="display: none;text-align: center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> </div> </div> </div> </div> </div>' };
            $('#ServicesTable').json2html(JSON.stringify(serviceRequest), addTemplate, { method: "prepend" });
        }

        BindButtonClickEvents();
    }
}

function BindButtonClickEvents() {
    $(".btnaccept").off('click').on('click', function (event) {

        var serviceRequestId = event.target.id.replace("btnaccept-", "");

        var isOperationInProgressForServiceRequest = IsOperationInProgressForServiceRequest(serviceRequestId);
        if (isOperationInProgressForServiceRequest)
            return;

        var spinnerId = "spinneraccept-" + serviceRequestId;
        var serviceRequestKey = $("#" + event.target.id).attr("key");
        UpdateBasicServiceRequestStatus(spinnerId, serviceRequestId, serviceRequestKey, 5);
    });

    $(".btndecline").off('click').on('click', function (event) {

        var serviceRequestId = event.target.id.replace("btndecline-", "");

        var isOperationInProgressForServiceRequest = IsOperationInProgressForServiceRequest(serviceRequestId);
        if (isOperationInProgressForServiceRequest)
            return;

        var spinnerId = "spinnerdecline-" + serviceRequestId;
        var serviceRequestKey = $("#" + event.target.id).attr("key");
        UpdateBasicServiceRequestStatus(spinnerId, serviceRequestId, serviceRequestKey, 4);

    });

    $(".btnignore").off('click').on('click', function (event) {
        var serviceRequestId = event.target.id.replace("btnignore-", "");

        var isOperationInProgressForServiceRequest = IsOperationInProgressForServiceRequest(serviceRequestId);
        if (isOperationInProgressForServiceRequest)
            return;

        var spinnerId = "spinnerignore-" + serviceRequestId;
        var serviceRequestKey = $("#" + event.target.id).attr("key");
        UpdateBasicServiceRequestStatus(spinnerId, serviceRequestId, serviceRequestKey, 3);

    });
}

function IsOperationInProgressForServiceRequest(serviceRequestId) {

    var acceptspinnerId = "#" + "spinneraccept-" + serviceRequestId;
    var acceptOperationInprogress;
    if ($(acceptspinnerId).length && ($(acceptspinnerId).css('display') == 'none' || $(acceptspinnerId).css("visibility") == "hidden")) {
        acceptOperationInprogress = false;
    }
    else {
        acceptOperationInprogress = true;
    }

    var declinespinnerId = "#" + "spinnerdecline-" + serviceRequestId;
    var declineOperationInprogress;
    if ($(declinespinnerId).length && ($(declinespinnerId).css('display') == 'none' || $(declinespinnerId).css("visibility") == "hidden")) {
        declineOperationInprogress = false;
    }
    else {
        declineOperationInprogress = true;
    }

    var ignorespinnerId = "#" + "spinnerignore-" + serviceRequestId;
    var ignoreOperationInprogress;
    if ($(ignorespinnerId).length && ($(ignorespinnerId).css('display') == 'none' || $(ignorespinnerId).css("visibility") == "hidden")) {
        ignoreOperationInprogress = false;
    }
    else {
        ignoreOperationInprogress = true;
    }

    return ((acceptOperationInprogress == true) || (declineOperationInprogress == true) || (ignoreOperationInprogress == true));
}

function UpdateBasicServiceRequestStatus(spinnerId, serviceRequestId, serviceRequestKey, newStatus) {
    try {

        var updateBasicRequestStatusUrl = "/ImperialHotel/HotelServicesAdministration/UpdateStatus/BasicService/" + window.BasicServiceRequestsMonitorHelpers.GetRequestType() + "/" + serviceRequestKey + "/" + newStatus + "/" + "NaN";

        $.ajax({
            url: updateBasicRequestStatusUrl,
            cache: false,
            type: "get",
            contentType: "application/json",
            async: true,
            retryLimit: 10,
            beforeSend: function (request) {
                $("#" + spinnerId).show();
            },
            success: function (result) {

            },
            completed: function () {
                if ($("#" + spinnerId).length)
                    $("#" + spinnerId).hide();
            },
            error: function (error) {

                if ($("#" + spinnerId).length)
                    $("#" + spinnerId).hide();

                console.log(error);
            }
        });

    }
    catch (error) {

        if ($("#" + spinnerId).length)
            $("#" + spinnerId).hide();

        console.log(error);
    }
    finally {

    }
}

function GetCustomTokenAndAuthorizeFirebase() {

    $.ajax({
        url: "/ImperialHotel/HotelServicesAdministration/GetFirebaseCustomToken",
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