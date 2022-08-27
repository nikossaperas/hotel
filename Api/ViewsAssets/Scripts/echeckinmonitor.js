$(document).ready(function () {

    window.PaymentMonitorHelpers = new Helpers();

    SetFirebaseListenerForAuthorizationStateChange();

    $("#ECheckInMonitorForm").on("submit", function (event) { event.preventDefault() });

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

            if (resultJsonObject.length == 0)
                window.ShowSnackBar('No Running Reservations');
            else if (resultJsonObject.length == 1)
                SelectSingleRadioButton();
            else
                window.ShowSnackBar('Please Select Reservation');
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
    GetDocuments(reservationCode);
}

function BindRadioButtonEvents() {
    $(".reservationradiobutton").change(function () {
        var reservationCode = $(this).val();
        GetDocuments(reservationCode);
    });
}


function GetDocuments(reservationCode) {


}