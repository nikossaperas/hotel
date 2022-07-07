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

        //Make the ajax call        
        CheckReservationsForRoomNumber(roomNumber);
    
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
};

function CheckReservationsForRoomNumber(roomNumber) {

    $.ajax({
        url: "/Reservations/GetCurrentReservationsForRoomNumber/" + roomNumber,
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

            if (resultJsonObject.length == 1) 
                SelectSingleRadioButton();                           
            //else
            //show snackbar for please select!!
        },
        statusCode: {
            401: function () {
                window.location = "/Reception/LogIn";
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
        var reservationCode = $(this).val();
        GetServicesForReservation(reservationCode);
    });
}

function GetServicesForReservation(reservationCode) {    
    if (window.PaymentMonitorHelpers.GetIsFirebaseAuthorized()) {
        GetServicesForReservationFromFirebase(reservationCode);        
    }
    else {
        GetCustomTokenAndAuthorizeFirebase();
        GetServicesForReservationFromFirebase(reservationCode);
    }
}

function GetServicesForReservationFromFirebase(reservationCode) {
    alert("GetServicesForReservationFromFirebase for Reservation Code: " + reservationCode);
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