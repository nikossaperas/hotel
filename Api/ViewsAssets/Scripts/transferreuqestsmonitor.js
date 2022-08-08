$(document).ready(function () {

    $("#TransferRequestsMonitorForm").on("submit", function (event) { event.preventDefault() });

    window.TransferRequestsMonitorHelpers = new Helpers("TransferRequests");

    $("#modeselectbutton").on('click', function (event) {

        if (window.TransferRequestsMonitorHelpers.GetIsInDetailsMode()) {
            window.TransferRequestsMonitorHelpers.SetIsInDetailsMode(false);
            $("#modeselectbutton").removeClass('roundbutton-selected');
        }
        else {
            window.TransferRequestsMonitorHelpers.SetIsInDetailsMode(true);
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

    this.RequestType = window.TransferRequestsMonitorHelpers.GetRequestType();

    this.Key = key;
    this.Id = value.Id;

    this.RoomNumber = value.RoomNumber;
    this.RoomNumberDisplayText = GetRoomNumberDisplayText(this.RoomNumber);
    function GetRoomNumberDisplayText(roomNumber) {
        return "Room Number:" + roomNumber;
    }

    this.RequestDataOne = GetRequestDataOne(this.RequestType, value);
    function GetRequestDataOne(requestType, value) {
        return "From:" + value.PickUpAddress + "\n" + "To:" + value.DestinationAddress;
    }

    this.RequestDataTwo = GetRequestDataTwo(this.RequestType, value);
    function GetRequestDataTwo(requestType, value) {
        return " ";
    }

    this.ImageFileName = GetImageFileName(this.RequestType);
    function GetImageFileName(requestType) {
        return "ic_menu_transfer_request.svg";
    }

    this.PaymentMethod = value.PaymentMethod;
    this.PaymentMethodDisplayText = GetPaymentMethodDisplayText(value.PaymentMethod);
    function GetPaymentMethodDisplayText(paymentMethod) {
        if (paymentMethod == "ChargeTheRoom")
            return "Room Charge";
        else if (paymentMethod == "CreditCard")
            return "Credit Card";
    }

    this.Total = value.Total;
    this.TotalDisplayText = this.Total + " €";

    this.RequestTypeDisplayText = GetRequestTypeDisplayText(this.RequestType);
    function GetRequestTypeDisplayText(requestType) {
        return "Transfer Request";
    }

    this.Status = value.Status;
    this.StatusDisplayText = GetStatusDisplayText(this.RequestType, value.Status);
    function GetStatusDisplayText(requestType, status) {
        if (status == 0)
            return "Received";
        else if (status == 1)
            return "Accepted (Unfulfilled Payment)"
        else if (status == 2)
            return "Declined";
        else if (status == 3)
            return "Paid";
        else if (status == 4)
            return "Uncompleted (Payment Failed)";
        else if (status == 5)
            return "Pending";
        else if (status == 6)
            return "InProgress";
        else if (status == 7)
            return "Uncompleted (Canceled)";
        else if (status == 8)
            return "Canceled";
        else if (status == 9)
            return "Auto Canceled";
        else if (status == 10)
            return "Completed";
        else if (status == -1)
            return "System Error";
        else if (status == 99)
            return "Uncompleted (Payment Incomplete)";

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

    this.FromLatLng = value.PickUpLat + "-" + value.PickUpLng;
    this.ToLatLng = value.DestinationLat + "-" + value.DestinationLng;
}

function Stop() {
    StopFirebaeAuthorizationTimer();
    ClearFirebaseListeners();
}

function ClearFirebaseListeners() {

    try {

        var listenersDictionary = window.TransferRequestsMonitorHelpers.GetListenersDictionary();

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
    window.TransferRequestsMonitorHelpers.SetListenersDictionary();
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

    if (!window.TransferRequestsMonitorHelpers.GetIsFirebaseAuthorized())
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
    var requestType = window.TransferRequestsMonitorHelpers.GetRequestType();

    var isInDetailsMode = window.TransferRequestsMonitorHelpers.GetInDetailsMode();
    if (isInDetailsMode) {
        GetAllTransferRequests(requestType);
    }
    else {
        GetPendingTransferRequests(requestType);
    }
}

function InitServicesListeners() {
    var requestType = window.TransferRequestsMonitorHelpers.GetRequestType();
    InitServiceRequestsListener(requestType);
}

function GetAllTransferRequests(requestType) {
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

function GetPendingTransferRequests(requestType) {
    try {
        var collectionRef = firebase.database().ref().child(requestType).orderByChild("Status");
        collectionRef.once('value', (snapshot) => {

            $("#spinner").hide();

            if (snapshot.numChildren() == 0) {
                window.ShowSnackBar('No Pending Service Requests');
            }
            else {

                var totalPendingTransferRequests = 0;

                snapshot.forEach(function (childSnapshot) {

                    var childData = childSnapshot.val();
                    var childStatus = childData.Status;
                    //Received || Accepted || Paid || InProgress
                    if (childStatus == 0 ||
                        childStatus == 1 ||
                        childStatus == 3 ||
                        childStatus == 6) {
                        totalPendingTransferRequests++;
                    }
                });

                if (totalPendingTransferRequests == 0) {
                    window.ShowSnackBar('No Pending Service Requests');
                }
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
            HandleTransferRequestAdded(new ServiceRequest(snapshot.val(), snapshot.key));
        });

        listenersArray.push(childAddedListener);

        var childChangedListener = collectionRef.on("child_changed", snapshot => {
            HandleTransferRequestChanged(new ServiceRequest(snapshot.val(), snapshot.key));
        });

        listenersArray.push(childChangedListener);

        var chlidRemovedListener = collectionRef.on("child_removed", snapshot => {
            HandleTransferRequestRemoved(new ServiceRequest(snapshot.val(), snapshot.key));
        });

        listenersArray.push(chlidRemovedListener);

        var listenersDictionary = window.TransferRequestsMonitorHelpers.GetListenersDictionary();

        listenersDictionary[requestType] = listenersArray;
    }
    catch (exception) {
        console.log(exception);
    }
}

function HandleTransferRequestRemoved(serviceRequest) {
    $('#tablerowwrapper-' + serviceRequest.Id).remove();
}

function HandleTransferRequestChanged(serviceRequest) {

    var isInDetailsMode = window.TransferRequestsMonitorHelpers.GetInDetailsMode();
    if (isInDetailsMode) {
        var updateTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"><div class="tablerow"><div class="tablecellone"><div class="tablecellwrapper"><div class="displayitem"> <img class="showdata" src="../../Images/ServiceIcons/${ImageFileName}" from="${FromLatLng}" to="${ToLatLng}" alt="" width="50" height="50"></div><div class="displayitem displayitembold">${TotalDisplayText}</div><div class="displayitem displayitembold">${PaymentMethodDisplayText}</div><div class="displayitem">${StatusDisplayText}</div></div></div><div class="tablecelltwo"><div class="tablecellwrapper"><div class="displayitem displayitembold">${RequestTypeDisplayText}</div><div class="displayitem">${RoomNumberDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div><div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div></div></div></div></div>' };
        $('#tablerowwrapper-' + serviceRequest.Id).json2html(JSON.stringify(serviceRequest), updateTemplate, { method: "replace" });

        BindDataClickEvents();
    }
    else {
        //Remove when Completed 10 or Declined 2 or PaymentFailed 4 or Pending 5 or Unkknown -1 or DireverCanceled 8 or UserCanceled 7
        if (serviceRequest.Status == 10 || serviceRequest.Status == 2 || serviceRequest.Status == 4 || serviceRequest.Status == 5 || serviceRequest.Status == -1 || serviceRequest.Status == 8 || serviceRequest.Status == 7)
            $('#tablerowwrapper-' + serviceRequest.Id).remove();
        else if (serviceRequest.Status == 1 || serviceRequest.Status == 3 || serviceRequest.Status == 6) { //Update on Accepted 1 or Paid 3 or InProgress 6  
            var updateTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"> <div class="tablerow"> <div class="tablecellone"> <div class="tablecellwrapper"> <div class="displayitem"> <img class ="showdata" src="../../Images/ServiceIcons/${ImageFileName}" from="${FromLatLng}" to="${ToLatLng}" alt="" width="50" height="50"> </div> <div class="displayitem displayitembold">${TotalDisplayText}</div> <div class="displayitem displayitembold">${PaymentMethodDisplayText}</div> <div class="displayitem">${StatusDisplayText}</div> </div> </div> <div class="tablecelltwo"> <div class="tablecellwrapper"> <div class="displayitem displayitembold">${RequestTypeDisplayText}</div> <div class="displayitem">${RoomNumberDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div> <div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div> <div class="buttons"> <div class="buttonspinnercontainer"> <div class="buttonwrapper"><div class="buttonwrapper buttonoverlay"> <div id="spinnerignore-${Id}" style="display:none;text-align:center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btndecline-${Id}" key="${Key}" class="displayitembutton btndecline">Decline</button> <div class="buttonwrapper buttonoverlay"> <div id="spinnerdecline-${Id}" style="display: none; text-align: center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btnaccept-${Id}" key="${Key}" class="displayitembutton btnaccept">Accept</button> <div class="buttonwrapper buttonoverlay"> <div id="spinneraccept-${Id}" style="display: none;text-align: center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> </div> </div> </div> </div> </div>' };
            $('#tablerowwrapper-' + serviceRequest.Id).json2html(JSON.stringify(serviceRequest), updateTemplate, { method: "replace" });
        }

        BindButtonClickEvents();
        BindDataClickEvents();
    }
}

function HandleTransferRequestAdded(serviceRequest) {
    var isInDetailsMode = window.TransferRequestsMonitorHelpers.GetInDetailsMode();
    if (isInDetailsMode) {
        let addTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"><div class="tablerow"><div class="tablecellone"><div class="tablecellwrapper"><div class="displayitem"> <img class="showdata" src="../../Images/ServiceIcons/${ImageFileName}" from="${FromLatLng}" to="${ToLatLng}" alt="" width="50" height="50"></div><div class="displayitem displayitembold">${TotalDisplayText}</div><div class="displayitem displayitembold">${PaymentMethodDisplayText}</div><div class="displayitem">${StatusDisplayText}</div></div></div><div class="tablecelltwo"><div class="tablecellwrapper"><div class="displayitem displayitembold">${RequestTypeDisplayText}</div><div class="displayitem">${RoomNumberDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div><div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div></div></div></div></div>' };
        $('#ServicesTable').json2html(JSON.stringify(serviceRequest), addTemplate, { method: "prepend" });

        BindDataClickEvents();
    }
    else {
        //Received 0 or Accepted 1 or or Paid 3 or InProgress 6
        if (serviceRequest.Status == 0 || serviceRequest.Status == 1 || serviceRequest.Status == 3 || serviceRequest.Status == 6) {
            let addTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"> <div class="tablerow"> <div class="tablecellone"> <div class="tablecellwrapper"> <div class="displayitem"> <img class="showdata" src="../../Images/ServiceIcons/${ImageFileName}" from="${FromLatLng}" to="${ToLatLng}" alt="" width="50" height="50"> </div> <div class="displayitem displayitembold">${TotalDisplayText}</div> <div class="displayitem displayitembold">${PaymentMethodDisplayText}</div> <div class="displayitem">${StatusDisplayText}</div> </div> </div> <div class="tablecelltwo"> <div class="tablecellwrapper"> <div class="displayitem displayitembold">${RequestTypeDisplayText}</div> <div class="displayitem">${RoomNumberDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div> <div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div> <div class="buttons"> <div class="buttonspinnercontainer"> <div class="buttonwrapper"><div class="buttonwrapper buttonoverlay"> <div id="spinnerignore-${Id}" style="display:none;text-align:center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btndecline-${Id}" key="${Key}" class="displayitembutton btndecline">Decline</button> <div class="buttonwrapper buttonoverlay"> <div id="spinnerdecline-${Id}" style="display: none; text-align: center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btnaccept-${Id}" key="${Key}" class="displayitembutton btnaccept">Accept</button> <div class="buttonwrapper buttonoverlay"> <div id="spinneraccept-${Id}" style="display: none;text-align: center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> </div> </div> </div> </div> </div>' };
            $('#ServicesTable').json2html(JSON.stringify(serviceRequest), addTemplate, { method: "prepend" });
        }

        BindButtonClickEvents();
        BindDataClickEvents();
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
        UpdateTransferRequestStatus(spinnerId, serviceRequestId, serviceRequestKey, 1);
    });

    $(".btndecline").off('click').on('click', function (event) {

        var serviceRequestId = event.target.id.replace("btndecline-", "");

        var isOperationInProgressForServiceRequest = IsOperationInProgressForServiceRequest(serviceRequestId);
        if (isOperationInProgressForServiceRequest)
            return;

        var spinnerId = "spinnerdecline-" + serviceRequestId;
        var serviceRequestKey = $("#" + event.target.id).attr("key");
        UpdateTransferRequestStatus(spinnerId, serviceRequestId, serviceRequestKey, 2);

    });
}

function BindDataClickEvents() {

    $(".showdata").off('click').on('click', function (event) {

        var fromlatlng = event.target.attributes["from"].value;
        var tolatlng = event.target.attributes["to"].value;
        ShowMap(fromlatlng, tolatlng);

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

function UpdateTransferRequestStatus(spinnerId, serviceRequestId, serviceRequestKey, newStatus) {
    try {

        var updateBasicRequestStatusUrl = "/HotelServicesAdministration/UpdateStatus/TransferRequest/" + serviceRequestKey + "/" + newStatus + "/" + "NaN";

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
                window.TransferRequestsMonitorHelpers.SetIsFirebaseAuthorized(true);
            } else {
                //No user is signed in.
                window.TransferRequestsMonitorHelpers.SetIsFirebaseAuthorized(false);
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
                window.TransferRequestsMonitorHelpers.SetIsFirebaseAuthorized(true);
            })
            .catch((error) => {
                console.log(error.message);
            });
    }
    catch (exception) {
        console.error(exception);
    }
}

function ShowMap(fromlatlng, tolatlng) {

    try {

        $(".mapdialog").dialog({
            modal: true,
            dialogClass: "mapdialogclass",
            closeOnEscape: true,
            title: "Pick Up - Destination Locations",
            width: 600,
            hright: 450,
            buttons: {
                Close: function () {
                    $(this).dialog('close');
                }
            },
            open: function (event, ui) {
                var mapOptions = {
                    center: new google.maps.LatLng(window.MykonosCenterLatitude, window.MykonosCenterLongitude),
                    zoom: 12,
                    mapTypeId: google.maps.MapTypeId.ROADMAP
                }
                var map = new google.maps.Map($("#dvMap")[0], mapOptions);

                var fromLat = fromlatlng.split("-")[0];
                var fromLng = fromlatlng.split("-")[1];

                var fromlocation = new google.maps.LatLng(fromLat, fromLng);
                new google.maps.Marker({
                    position: fromlocation,
                    label: "A",
                    title: "PICK UP",
                    map: map
                });

                var toLat = tolatlng.split("-")[0];
                var toLng = tolatlng.split("-")[1];
                var tolocation = new google.maps.LatLng(toLat, toLng);
                new google.maps.Marker({
                    position: tolocation,
                    label: "B",
                    title: "DESTINATION",
                    map: map
                });
            }
        });

    }
    catch (error) {

    }
}
