$(document).ready(function () {

    window.PaymentMonitorHelpers = new Helpers();

    SetFirebaseListenerForAuthorizationStateChange();

    $("#PaymentsMonitorForm").on("submit", function (event) { event.preventDefault() });

    $("#CheckBtn").click(function () {

        //Validate text box!
        var roomNumber = $('#RoomNumber').val();
        if (roomNumber === ' ' || roomNumber === '')
            return;

        //Clear the radio button
        $('#ReservationRadioButtonGroup').empty();
        $("#ServicesTable").empty();

        //Make the ajax call        
        CheckReservationsForRoomNumber(roomNumber);

    });


    $("#backbutton").click(function () {
        window.location = "/ImperialHotel/Reception/Menu";
    });

});

Helpers = function () {

    this.FirebaseAuthorized = false;

    this.GetIsFirebaseAuthorized = function () {
        return this.FirebaseAuthorized;
    };

    this.SetIsFirebaseAuthorized = function (firebaseAuthorized) {
        this.FirebaseAuthorized = firebaseAuthorized;
    };

    this.mealServiceRequests = null;
    this.transferServiceRequests = null;
    this.wineServiceRequests = null;

    this.ResetServiceRequests = function () {

        this.mealServiceRequests = null;
        this.transferServiceRequests = null;
        this.wineServiceRequests = null;
    }

    this.GetServiceRequests = function () {

        var allServiceRequests = this.mealServiceRequests.concat(this.transferServiceRequests, this.wineServiceRequests);

        return allServiceRequests.sort((a, b) => (a.RequestTime > b.RequestTime) ? -1 : ((b.RequestTime > a.RequestTime) ? 1 : 0));
    }

    this.SetServiceRequests = function (mealRequests, transferRequests, wineRequests) {

        if (mealRequests != null)
            this.mealServiceRequests = mealRequests;
        if (transferRequests != null)
            this.transferServiceRequests = transferRequests;
        if (wineRequests != null)
            this.wineServiceRequests = wineRequests;
    }

    this.AreServiceRequestsSet = function () {
        if (this.mealServiceRequests != null && this.transferServiceRequests != null && this.wineServiceRequests != null)
            return true;
        else
            return false;
    }
};

ServiceRequest = function (requestType, value) {
        
    this.RequestDataOne = GetRequestDataOne(requestType, value);
    function GetRequestDataOne(requestType, value) {
        if (requestType == "WineRequests")
            return " ";
        else if (requestType == "TransferRequests") {
            var fromAddress = "From:" + value.PickUpAddress;
            return fromAddress;
        }
        else if (requestType == "MealRequests") {
            if (value.HaveOnRestaurant == true)
                return "On the Restaurant";
            else
                return "On the Room";
        }
    }

    this.RequestDataTwo = GetRequestDataTwo(requestType, value);
    function GetRequestDataTwo(requestType, value) {
        if (requestType == "WineRequests")
            return " ";
        else if (requestType == "TransferRequests") {
            var toAddress = " To:" + value.DestinationAddress;
            return toAddress;
        }
        else if (requestType == "MealRequests") {
            return " ";
        }
    }

    this.ImageFileName = GetImageFileName(requestType);
    function GetImageFileName(requestType) {
        if (requestType == "WineRequests")
            return "ic_menu_wine.svg";
        else if (requestType == "TransferRequests") {
            return "ic_menu_transfer_request.svg";
        }
        else if (requestType == "MealRequests") {
            return "ic_menu_meal_request.svg";
        }
    }

    this.PaymentMethod = value.PaymentMethod;
    this.PaymentMethodDisplayText = GetPaymentMethodDisplayText(value.PaymentMethod);
    function GetPaymentMethodDisplayText(paymentMethod) {
        if (paymentMethod == "ChargeTheRoom")
            return "(Room Charge)";
        else if (paymentMethod == "CreditCard") {
            return "(Credit Card)";
        }
    }

    this.Total = value.Total;
    this.TotalDisplayText = 'Total: ' + value.Total + "€";

    this.RequestType = requestType;
    this.RequestTypeDisplayText = GetRequestTypeDisplayText(requestType);
    function GetRequestTypeDisplayText(requestType) {
        if (requestType == "MealRequests")
            return "Meal Request";
        else if (requestType == "TransferRequests")
            return "Transfer Request";
        else if (requestType == "WineRequests")
            return "Wine Request";
    }

    this.Status = value.Status;
    this.StatusDisplayText = GetStatusDisplayText(requestType, value.Status);
    function GetStatusDisplayText(requestType, status) {
        if (requestType == "TransferRequests") {
            if (status == 0)
                return "Status: " + "Received";
            else if (status == 1) {
                return "Status: " + "Accepted (Unfulfilled Payment)"
            }
            else if (status == 2) {
                return "Status: " + "Declined"
            }
            else if (status == 3) {
                return "Status: " + "Paid"
            }
            else if (status == 4) {
                return "Status: " + "Uncompleted (Payment Failed)"
            }
            else if (status == 5) {
                return "Status: " + "Pending"
            }
            else if (status == 6) {
                return "Status: " + "InProgress"
            }
            else if (status == 7) {
                return "Status: " + "Uncompleted (Canceled)"
            }
            else if (status == 8) {
                return "Status: " + "Canceled"
            }
            else if (status == 9) {
                return "Status: " + "Auto Canceled"
            }
            else if (status == 10) {
                return "Status: " + "Completed"
            }
            else if (status == -1) {
                return "Status: " + "System Error"
            }
            else if (status == 99) {
                return "Status: " + "Uncompleted (Payment Incomplete)"
            }            
        }
        else if (requestType == "WineRequests") {
            if (status == 0)
                return "Status: " + "Received";
            else if (status == 1) {
                return "Status: " + "Accepted (Unfulfilled Payment)"
            }
            else if (status == 2) {
                return "Status: " + "Declined"
            }
            else if (status == 3) {
                return "Status: " + "Paid"
            }
            else if (status == 4) {
                return "Status: " + "Uncompleted (Payment Failed)"
            }
            else if (status == 5) {
                return "Status: " + "Pending"
            }
            else if (status == 6) {
                return "Status: " + "Uncompleted (Canceled)"
            }
            else if (status == 7) {
                return "Status: " + "Canceled"
            }
            else if (status == 8) {
                return "Status: " + "Auto Canceled"
            }
            else if (status == 9) {
                return "Status: " + "Completed"
            }           
            else if (status == -1) {
                return "Status: " + "System Error"
            }
            else if (status == 99) {
                return "Status: " + "Uncompleted (Payment Incomplete)"
            }            
        }
        else if (requestType == "MealRequests") {
            if (status == 0)
                return "Status: " + "Received";
            else if (status == 1) {
                return "Status: " + "Accepted (Unfulfilled Payment)"
            }
            else if (status == 2) {
                return "Status: " + "Declined"
            }
            else if (status == 3) {
                return "Status: " + "Paid"
            }
            else if (status == 4) {
                return "Status: " + "Uncompleted (Payment Failed)"
            }
            else if (status == 5) {
                return "Status: " + "Pending"
            }
            else if (status == 6) {
                return "Status: " + "Uncompleted (Canceled)"
            }
            else if (status == 7) {
                return "Status: " + "Canceled"
            }
            else if (status == 8) {
                return "Status: " + "Auto Canceled"
            }
            else if (status == 9) {
                return "Status: " + "Completed"
            }
            else if (status == -1) {
                return "Status: " + "System Error"
            }
            else if (status == 99) {
                return "Status: " + "Uncompleted (Payment Incomplete)"
            }     
        }
    }

    this.RequestTime = value.RequestTime;
    this.RequestTimeDisplayText = GetRequestTimeDisplayText(value.RequestTime);
    function GetRequestTimeDisplayText(requestTime) {

        var date = new Date(requestTime);

        var d = date.getDate();
        var m = date.getMonth() + 1; //Month from 0 to 11
        var y = date.getFullYear();

        var hours = date.getHours();
        var minutes = date.getMinutes();

        return 'Requested On:' + (d <= 9 ? '0' + d : d) + '-' + (m <= 9 ? '0' + m : m) + '-' + '' + y + ' ' + hours + ':' + minutes;
    }
}

function CheckReservationsForRoomNumber(roomNumber) {

    $.ajax({
        url: "/ImperialHotel/Reservations/GetCurrentReservationsForRoomNumber/" + roomNumber,
        cache: false,
        type: "get",
        beforeSend: function (request) {
            $("#CheckBtnLoading").show();
            request.setRequestHeader("PartnerToken", Cookies.get("PartnerToken"));
        },
        complete: function () {
            $("#CheckBtnLoading").hide();
        },
        dataType: "text",
        contentType: "application/json",
        async: true,
        success: function (result) {

            var resultJsonObject = $.parseJSON(result);
            for (var i = 0; i < resultJsonObject.length; i++) {

                var radioButton = '<input type="radio"' + ' class="reservationradiobutton"' + ' id="' + resultJsonObject[i].ReservationCode + '"' + ' name="ReservationRadioButton" value="' + resultJsonObject[i].ReservationCode + '">';

                if (i != 0)
                    radioButton = '<br>' + radioButton

                var radioButtonTextOne = resultJsonObject[i].EMail;
                var labelOne = '<label for="' + resultJsonObject[i].ReservationCode + '">' + radioButtonTextOne + ' </label><br>';

                var radioButtonTextTwo = 'CheckIn:' + resultJsonObject[i].CheckInDate + ' CheckOut:' + resultJsonObject[i].CheckOutDate;
                var labelTwo = '<label for="' + resultJsonObject[i].ReservationCode + '">' + radioButtonTextTwo + ' </label>';

                $('#ReservationRadioButtonGroup').append(radioButton + '<div style="display:inline-block">' + labelOne + labelTwo + ' </div>');
            }

            BindRadioButtonEvents();

            if (resultJsonObject.length == 0)
                window.ShowSnackBar('No Running Reservations');
            else if (resultJsonObject.length == 1)
                SelectSingleRadioButton();
            else
                window.ShowSnackBar('Please Select Reservation');
        },
        statusCode: {
            401: function () {
                window.location = "/ImperialHotel/Reception/LogIn";
            }
        },
        error: function (error) {

            console.log(error);
        }
    });
}

function SelectSingleRadioButton() {
    $('.reservationradiobutton').prop("checked", true);
    var reservationCode = $('.reservationradiobutton').attr('id');
    GetServicesForReservation(reservationCode);
}

function BindRadioButtonEvents() {
    $(".reservationradiobutton").change(function () {
        ClearServiceRequests();
        var reservationCode = $(this).val();
        GetServicesForReservation(reservationCode);
    });
}

function ClearServiceRequests() {
    window.PaymentMonitorHelpers.ResetServiceRequests();
    $("#ServicesTable").empty();
}

function GetServicesForReservation(reservationCode) {

    $("#spinner").show();

    if (window.PaymentMonitorHelpers.GetIsFirebaseAuthorized()) {
        GetServicesForReservationFromFirebase(reservationCode);
    }
    else {
        GetCustomTokenAndAuthorizeFirebase();
        GetServicesForReservationFromFirebase(reservationCode);
    }
}

function GetServicesForReservationFromFirebase(reservationCode) {
    GetPendingBasicServiceRequests("MealRequests", reservationCode);
    GetPendingBasicServiceRequests("TransferRequests", reservationCode);
    GetPendingBasicServiceRequests("WineRequests", reservationCode);
}

function AddToServiceRequests(requestType, serviceRequests) {

    if (requestType == "MealRequests") {
        window.PaymentMonitorHelpers.SetServiceRequests(serviceRequests, null, null);
        RenderServiceRequests();
    }

    if (requestType == "TransferRequests") {
        window.PaymentMonitorHelpers.SetServiceRequests(null, serviceRequests, null);
        RenderServiceRequests();
    }

    if (requestType == "WineRequests") {
        window.PaymentMonitorHelpers.SetServiceRequests(null, null, serviceRequests);
        RenderServiceRequests();
    }
}

function RenderServiceRequests() {

    if (window.PaymentMonitorHelpers.AreServiceRequestsSet()) {

        $("#spinner").hide();

        var serviceRequests = window.PaymentMonitorHelpers.GetServiceRequests();

        if (serviceRequests.length > 0) {
            let template = { 'html': '  <div class="tablerowwrapper"><div class="tablerow"><div class="tablecellone"><div class="tablecellwrapper"><div class="displayitem"><img src="../../Images/ImperialHotel/ServiceIcons/${ImageFileName}" alt="" width="50" height="50"></div><div class="displayitem displayitembold">${TotalDisplayText}</div><div class="displayitem displayitembold">${PaymentMethodDisplayText}</div></div></div><div class="tablecelltwo"><div class="tablecellwrapper"><div class="displayitem displayitembold">${RequestTypeDisplayText}</div><div class="displayitem">${StatusDisplayText}</div><div class="displayitem">${RequestTimeDisplayText}</div><div class="displayitem">${RequestDataOne}</div><div class="displayitem">${RequestDataTwo}</div></div></div></div></div>' };
            $('#ServicesTable').json2html(JSON.stringify(serviceRequests), template);
        }
        else {
            window.ShowSnackBar('No Service Requests Found');
        }        
    }

}

function GetPendingBasicServiceRequests(requestType, reservationCode) {
    try {

        var serviceRequests = [];
        var collectionRef = firebase.database().ref().child(requestType).orderByChild("ReservationCode").equalTo(reservationCode);
        collectionRef.once('value', (snapshot) => {
            snapshot.forEach(function (childSnapshot) {
                var value = childSnapshot.val();
                var paymentMethodValue = value.PaymentMethod;
                if (paymentMethodValue != null && value.PaymentMethod != '') {

                    serviceRequests.push(new ServiceRequest(requestType, value));
                }
            });
            AddToServiceRequests(requestType, serviceRequests);
        });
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
                window.PaymentMonitorHelpers.SetIsFirebaseAuthorized(true);
            } else {
                //No user is signed in.
                window.PaymentMonitorHelpers.SetIsFirebaseAuthorized(false);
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
                window.PaymentMonitorHelpers.SetIsFirebaseAuthorized(true);
            })
            .catch((error) => {
                console.log(error.message);
            });
    }
    catch (exception) {
        console.error(exception);
    }
}