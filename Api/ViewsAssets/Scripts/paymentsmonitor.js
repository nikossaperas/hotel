$(document).ready(function () {

    $("#PaymentsMonitorForm").on("submit", function (event) { event.preventDefault() });

    $("#CheckBtn").click(function () {

        //Validate text box!
        var roomNumber = $('#RoomNumber').val();
        if (roomNumber === ' ' || roomNumber === '')
            return;

        //Clear the radio button
        $('#ReservationRadioButtonGroup').empty();

        //Make the ajax call
        $("#CheckBtnLoading").show();
        CheckReservationsForRoomNumber(roomNumber);
    });
});


function CheckReservationsForRoomNumber(roomNumber) {

    $.ajax({
        url: "/Reservations/GetCurrentReservationsForRoomNumber/" + roomNumber,
        cache: false,
        type: "get",
        beforeSend: function (request) {
            request.setRequestHeader("PartnerToken", Cookies.get("PartnerToken"));
        },
        dataType: "text",
        contentType: "application/json",
        async: true,
        success: function (result) {

            $("#CheckBtnLoading").hide();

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

            $("#CheckBtnLoading").hide();

            console.log(error);
        }
    });
}

function SelectSingleRadioButton() {
    $('.reservationradiobutton').prop("checked", true);
}

function BindRadioButtonEvents() {    
    $(".reservationradiobutton").change(function () {
        var reservationCode = $(this).val();
        GetServicesForReservation(reservationCode);
    });    
}

function GetServicesForReservation(reservationCode) {

    alert("GetServicesForReservation!");

}