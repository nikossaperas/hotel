$(document).ready(function () {

    $("#tabs").tabs({
        active: 0,
        activate: function (event, ui) {

            var currentTabIndex = ui.newTab.index();
            if (currentTabIndex == 1) {

                //Clear the existing menu
                ClearBreakfastMenu();
                GetBreakfastMenu();
            }
        }

    });

    $("#BreakfastRequestsMonitorForm").on("submit", function (event) { event.preventDefault() });
    $("#BreakfastMenuForm").on("submit", function (event) { event.preventDefault() });

    window.BreakfastRequestsMonitorHelpers = new Helpers("BreakfastRequests");
    window.BreakfastMenuHelpers = new MenuHelpers();

    $("#backbutton").click(function () {
        window.location = "/ImperialHotel/HotelServicesAdministration/ServicesMonitor";
    });

    $("#modeselectbutton").on('click', function (event) {

        if (window.BreakfastRequestsMonitorHelpers.GetIsInDetailsMode()) {
            window.BreakfastRequestsMonitorHelpers.SetIsInDetailsMode(false);
            $("#modeselectbutton").removeClass('roundbutton-selected');
        }
        else {
            window.BreakfastRequestsMonitorHelpers.SetIsInDetailsMode(true);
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

MenuHelpers = function () {

    this.Menu = null;

    this.SetMenu = function (menu) {
        this.Menu = menu;
    }

    this.GetMenu = function () {
        return this.Menu;
    }
}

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

    this.RequestType = window.BreakfastRequestsMonitorHelpers.GetRequestType();

    this.Key = key;
    this.Id = value.Id;

    this.RoomNumber = value.RoomNumber;
    this.RoomNumberDisplayText = GetRoomNumberDisplayText(this.RoomNumber);
    function GetRoomNumberDisplayText(roomNumber) {
        return "Room Number:" + roomNumber;
    }

    this.RequestDataOne = GetRequestDataOne(this.RequestType, value);
    function GetRequestDataOne(requestType, value) {
        return "";
    }

    this.RequestDataTwo = GetRequestDataTwo(this.RequestType, value);
    function GetRequestDataTwo(requestType, value) {
        return " ";
    }

    this.ImageFileName = GetImageFileName(this.RequestType);
    function GetImageFileName(requestType) {
        return "ic_menu_breakfast_in_bed.svg";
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
    this.TotalDisplayText = "";

    this.RequestTypeDisplayText = GetRequestTypeDisplayText(this.RequestType);
    function GetRequestTypeDisplayText(requestType) {
        return "Breakfast Request";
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

    this.FromLatLng = value.PickUpLat + "-" + value.PickUpLng;
    this.ToLatLng = value.DestinationLat + "-" + value.DestinationLng;
}

function Stop() {
    StopFirebaeAuthorizationTimer();
    ClearFirebaseListeners();
}

function ClearFirebaseListeners() {

    try {

        var listenersDictionary = window.BreakfastRequestsMonitorHelpers.GetListenersDictionary();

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
    window.BreakfastRequestsMonitorHelpers.SetListenersDictionary();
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

    if (!window.BreakfastRequestsMonitorHelpers.GetIsFirebaseAuthorized())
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
    var requestType = window.BreakfastRequestsMonitorHelpers.GetRequestType();

    var isInDetailsMode = window.BreakfastRequestsMonitorHelpers.GetInDetailsMode();
    if (isInDetailsMode) {
        GetAllBreakfastRequests(requestType);
    }
    else {
        GetPendingBreakfastRequests(requestType);
    }
}

function InitServicesListeners() {
    var requestType = window.BreakfastRequestsMonitorHelpers.GetRequestType();
    InitServiceRequestsListener(requestType);
}

function GetAllBreakfastRequests(requestType) {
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

function GetPendingBreakfastRequests(requestType) {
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
            HandleBreakfastRequestAdded(new ServiceRequest(snapshot.val(), snapshot.key));
        });

        listenersArray.push(childAddedListener);

        var childChangedListener = collectionRef.on("child_changed", snapshot => {
            HandleBreakfastRequestChanged(new ServiceRequest(snapshot.val(), snapshot.key));
        });

        listenersArray.push(childChangedListener);

        var chlidRemovedListener = collectionRef.on("child_removed", snapshot => {
            HandleBreakfastRequestRemoved(new ServiceRequest(snapshot.val(), snapshot.key));
        });

        listenersArray.push(chlidRemovedListener);

        var listenersDictionary = window.BreakfastRequestsMonitorHelpers.GetListenersDictionary();

        listenersDictionary[requestType] = listenersArray;
    }
    catch (exception) {
        console.log(exception);
    }
}

function HandleBreakfastRequestRemoved(serviceRequest) {
    $('#tablerowwrapper-' + serviceRequest.Id).remove();
}

function HandleBreakfastRequestChanged(serviceRequest) {

    //TODO:Change the HTML Template updated

    var isInDetailsMode = window.BreakfastRequestsMonitorHelpers.GetInDetailsMode();
    if (isInDetailsMode) {
        var updateTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"><div class="tablerow"><div class="tablecellone"><div class="tablecellwrapper"><div class="displayitem"> <img class="showdata" src="../../Images/ImperialHotel/ServiceIcons/${ImageFileName}" from="${FromLatLng}" to="${ToLatLng}" alt="" width="50" height="50"></div><div class="displayitem displayitembold">${TotalDisplayText}</div><div class="displayitem displayitembold">${PaymentMethodDisplayText}</div><div class="displayitem">${StatusDisplayText}</div></div></div><div class="tablecelltwo"><div class="tablecellwrapper"><div class="displayitem displayitembold">${RequestTypeDisplayText}</div><div class="displayitem">${RoomNumberDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div><div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div></div></div></div></div>' };
        $('#tablerowwrapper-' + serviceRequest.Id).json2html(JSON.stringify(serviceRequest), updateTemplate, { method: "replace" });

        BindDataClickEvents();
    }
    else {
        //Remove when Completed 10 or Declined 2 or PaymentFailed 4 or Pending 5 or Unkknown -1 or DireverCanceled 8 or UserCanceled 7 or System Cancelled 9 
        if (serviceRequest.Status == 10 || serviceRequest.Status == 2 || serviceRequest.Status == 4 || serviceRequest.Status == 5 || serviceRequest.Status == -1 || serviceRequest.Status == 8 || serviceRequest.Status == 7 || serviceRequest.Status == 9) {
            $('#tablerowwrapper-' + serviceRequest.Id).remove();
        }
        else if (serviceRequest.Status == 3 || serviceRequest.Status == 6) { //on Paid 3 or InProgress 6 remove it, the Android driver can update the request status!
            $('#tablerowwrapper-' + serviceRequest.Id).remove();
        }//Accepted(Unfulfilled Payment) 1
        else if (serviceRequest.Status == 1) {
            var updateTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"> <div class="tablerow"> <div class="tablecellone"> <div class="tablecellwrapper"> <div class="displayitem"> <img class="showdata" src="../../Images/ImperialHotel/ServiceIcons/${ImageFileName}" from="${FromLatLng}" to="${ToLatLng}" alt="" width="50" height="50"> </div> <div class="displayitem displayitembold">${TotalDisplayText}</div> <div class="displayitem displayitembold">${PaymentMethodDisplayText}</div> <div class="displayitem">${StatusDisplayText}</div> </div> </div> <div class="tablecelltwo"> <div class="tablecellwrapper"> <div class="displayitem displayitembold">${RequestTypeDisplayText}</div> <div class="displayitem">${RoomNumberDisplayText}</div> <div class="displayitem">${RequestTimeDisplayText}</div> <div class="displayitem">${RequestDataOne}</div> <div class="displayitem">${RequestDataTwo}</div> <div class="buttons"> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button key="${Key}" class="displayitembutton displayitembuttongray btndecline">Pending Payment</button> </div> </div> </div> </div> </div> </div> </div>' };
            $('#tablerowwrapper-' + serviceRequest.Id).json2html(JSON.stringify(serviceRequest), updateTemplate, { method: "replace" });
        }

        BindButtonClickEvents();
        BindDataClickEvents();
    }
}

function HandleBreakfastRequestAdded(serviceRequest) {

    //TODO:Change the HTML Template added

    var isInDetailsMode = window.BreakfastRequestsMonitorHelpers.GetInDetailsMode();
    if (isInDetailsMode) {
        let addTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"><div class="tablerow"><div class="tablecellone"><div class="tablecellwrapper"><div class="displayitem"> <img class="showdata" src="../../Images/ImperialHotel/ServiceIcons/${ImageFileName}" from="${FromLatLng}" to="${ToLatLng}" alt="" width="50" height="50"></div><div class="displayitem displayitembold">${TotalDisplayText}</div><div class="displayitem displayitembold">${PaymentMethodDisplayText}</div><div class="displayitem">${StatusDisplayText}</div></div></div><div class="tablecelltwo"><div class="tablecellwrapper"><div class="displayitem displayitembold">${RequestTypeDisplayText}</div><div class="displayitem">${RoomNumberDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div><div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div></div></div></div></div>' };
        $('#ServicesTable').json2html(JSON.stringify(serviceRequest), addTemplate, { method: "prepend" });

        BindDataClickEvents();
    }
    else {
        //Received 0
        if (serviceRequest.Status == 0) {
            let addTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"> <div class="tablerow"> <div class="tablecellone"> <div class="tablecellwrapper"> <div class="displayitem"> <img class="showdata" src="../../Images/ImperialHotel/ServiceIcons/${ImageFileName}" from="${FromLatLng}" to="${ToLatLng}" alt="" width="50" height="50"> </div> <div class="displayitem displayitembold">${TotalDisplayText}</div> <div class="displayitem displayitembold">${PaymentMethodDisplayText}</div> <div class="displayitem">${StatusDisplayText}</div> </div> </div> <div class="tablecelltwo"> <div class="tablecellwrapper"> <div class="displayitem displayitembold">${RequestTypeDisplayText}</div> <div class="displayitem">${RoomNumberDisplayText}</div> <div class="displayitem">${RequestTimeDisplayText}</div> <div class="displayitem">${RequestDataOne}</div> <div class="displayitem">${RequestDataTwo}</div> <div class="buttons"> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btndecline-${Id}" key="${Key}" class="displayitembutton btndecline">Decline</button> <div class="buttonwrapper buttonoverlay"> <div id="spinnerdecline-${Id}" style="display: none; text-align: center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button id="btnaccept-${Id}" key="${Key}" class="displayitembutton btnaccept">Accept</button> <div class="buttonwrapper buttonoverlay"> <div id="spinneraccept-${Id}" style="display: none;text-align: center" class="loading-2"> <div class="spinner"> <div class="circle circle-1"> <div class="circle-inner circle-1-inner-white"></div> </div> <div class="circle circle-2"> <div class="circle-inner circle-2-inner-white"></div> </div> </div> </div> </div> </div> </div> </div> </div> </div> </div> </div>' };
            $('#ServicesTable').json2html(JSON.stringify(serviceRequest), addTemplate, { method: "prepend" });
        }//Accepted(Unfulfilled Payment) 1
        else if (serviceRequest.Status == 1) {
            let addTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper"> <div class="tablerow"> <div class="tablecellone"> <div class="tablecellwrapper"> <div class="displayitem"> <img class="showdata" src="../../Images/ImperialHotel/ServiceIcons/${ImageFileName}" from="${FromLatLng}" to="${ToLatLng}" alt="" width="50" height="50"> </div> <div class="displayitem displayitembold">${TotalDisplayText}</div> <div class="displayitem displayitembold">${PaymentMethodDisplayText}</div> <div class="displayitem">${StatusDisplayText}</div> </div> </div> <div class="tablecelltwo"> <div class="tablecellwrapper"> <div class="displayitem displayitembold">${RequestTypeDisplayText}</div> <div class="displayitem">${RoomNumberDisplayText}</div> <div class="displayitem">${RequestTimeDisplayText}</div> <div class="displayitem">${RequestDataOne}</div> <div class="displayitem">${RequestDataTwo}</div> <div class="buttons"> <div class="buttonspinnercontainer"> <div class="buttonwrapper"> <button key="${Key}" class="displayitembutton displayitembuttongray btndecline">Pending Payment</button> </div> </div> </div> </div> </div> </div> </div>' };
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
        UpdateBreakfastRequestStatus(spinnerId, serviceRequestId, serviceRequestKey, 1);
    });

    $(".btndecline").off('click').on('click', function (event) {

        var serviceRequestId = event.target.id.replace("btndecline-", "");

        var isOperationInProgressForServiceRequest = IsOperationInProgressForServiceRequest(serviceRequestId);
        if (isOperationInProgressForServiceRequest)
            return;

        var spinnerId = "spinnerdecline-" + serviceRequestId;
        var serviceRequestKey = $("#" + event.target.id).attr("key");
        UpdateBreakfastRequestStatus(spinnerId, serviceRequestId, serviceRequestKey, 2);

    });
}

function BindDataClickEvents() {

    $(".showdata").off('click').on('click', function (event) {
        ShowDetails();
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

    return ((acceptOperationInprogress == true) || (declineOperationInprogress == true));
}

function UpdateBreakfastRequestStatus(spinnerId, serviceRequestId, serviceRequestKey, newStatus) {
    try {

        var updateBasicRequestStatusUrl = "/ImperialHotel/HotelServicesAdministration/UpdateStatus/BreakfastRequest/" + serviceRequestKey + "/" + newStatus + "/" + "NaN";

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
                window.BreakfastRequestsMonitorHelpers.SetIsFirebaseAuthorized(true);
            } else {
                //No user is signed in.
                window.BreakfastRequestsMonitorHelpers.SetIsFirebaseAuthorized(false);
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
                window.BreakfastRequestsMonitorHelpers.SetIsFirebaseAuthorized(true);
            })
            .catch((error) => {
                console.log(error.message);
            });
    }
    catch (exception) {
        console.error(exception);
    }
}

function ShowDetails() {
    //TODO
}

function ApplyBreakfastMenu() {

    var breakfastMenu = window.BreakfastMenuHelpers.GetMenu();

    for (var i = 0; i < breakfastMenu.MenuCategories.length; i++) {

        var category = breakfastMenu.MenuCategories[i];
        
        let categoryTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper menutablerowwrapper"><div class="tablerow tablerowtitle"> <div class="tablecell tablecelltitle"> ${Name} </div>  </div></div>' };
        $('#MenuTable').json2html(JSON.stringify(category), categoryTemplate, { method: "append" });

        for (var j = 0; j < category.CategoryItems.length; j++) {

            var categoryItem = category.CategoryItems[j];

            let categoryItemTemplate;
            if (categoryItem.IsAvailable)
                categoryItemTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper menutablerowwrapper"> <div class="tablerow menutablerow"> <div class="menutablecellone"> ${Name} <div> <p class="menuitem"> Title: </p> <p class="menuitemvalue"> ${Title} </p> </div> <div> <p class="menuitem"> Short Description: </p> <p class="menuitemvalue"> ${ShortDescription}  </p> </div> </div> <div class="menutablecelltwo"> ${Name} <div> <input type="checkbox" id="CategoryItemIsAvailable-${Id}" checked="true" name="" value=""> </div> <div class="centeralign"> <img class="showdata" src="../../Images/ImperialHotel/ServiceIcons/ic_menu_delete.svg" alt="" width="25" height="25"> </div> </div> </div> </div>' };
            else
                categoryItemTemplate = { 'html': '<div id="tablerowwrapper-${Id}" class="tablerowwrapper menutablerowwrapper"> <div class="tablerow menutablerow"> <div class="menutablecellone"> ${Name} <div> <p class="menuitem"> Title: </p> <p class="menuitemvalue"> ${Title} </p> </div> <div> <p class="menuitem"> Short Description: </p> <p class="menuitemvalue"> ${ShortDescription}  </p> </div> </div> <div class="menutablecelltwo"> ${Name} <div> <input type="checkbox" id="CategoryItemIsAvailable-${Id}" name="" value=""> </div> <div class="centeralign"> <img class="showdata" src="../../Images/ImperialHotel/ServiceIcons/ic_menu_delete.svg" alt="" width="25" height="25"> </div> </div> </div> </div>' };

            $('#MenuTable').json2html(JSON.stringify(categoryItem), categoryItemTemplate, { method: "append" });

        }
    }
}

function ClearBreakfastMenu() {
    $("#MenuTable").empty();
    window.BreakfastMenuHelpers.SetMenu(null);
}

function GetBreakfastMenu() {

    $.ajax({
        url: "/ImperialHotel/Breakfast/GetBreakfastMenu",
        cache: false,
        type: "get",
        contentType: "application/json",
        async: false,
        retryLimit: 10,
        beforeSend: function (request) {
            $("#menuspinner").show();
        },
        success: function (result) {
            window.BreakfastMenuHelpers.SetMenu(result);
            $("#menuspinner").hide();
            ApplyBreakfastMenu();
        },
        completed: function () {
            $("#menuspinner").hide();
        },
        error: function (error) {
            console.log(error);
            $("#menuspinner").hide();
        }
    });
}
