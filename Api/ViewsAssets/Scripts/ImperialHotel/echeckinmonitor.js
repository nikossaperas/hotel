$(document).ready(function () {

    $("#ECheckInMonitorForm").on("submit", function (event) { event.preventDefault() });

    $("#CheckBtn").click(function () {

        //Validate text box!
        var roomNumber = $('#RoomNumber').val();
        if (roomNumber === ' ' || roomNumber === '')
            return;

        //Clear the radio button
        $('#ReservationRadioButtonGroup').empty();

        //Make the ajax call        
        CheckAllReservationsForRoomNumber(roomNumber);

    });

    $("#backbutton").click(function () {
        window.location = "/ImperialHotel/Reception/Menu";
    });
});

function CheckAllReservationsForRoomNumber(roomNumber) {

    $.ajax({
        url: "/ImperialHotel/Reservations/GetAllReservationsForRoomNumber/" + roomNumber,
        cache: false,
        type: "get",
        beforeSend: function (request) {
            $("#CheckBtnLoading").show();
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

function GetEChekinDocumentsForReservation(reservationCode, roomNumber) {
    document.getElementById('download_file_iframe').src = "/ImperialHotel/GetECheckInData/" + reservationCode;
}

function SelectSingleRadioButton() {
    $('.reservationradiobutton').prop("checked", true);
    var reservationCode = $('.reservationradiobutton').attr('id');
    var roomNumber = $('#RoomNumber').val();
    CheckECheckinDocumentsExist(reservationCode);
}

function BindRadioButtonEvents() {
    $(".reservationradiobutton").change(function () {
        var reservationCode = $(this).val();
        var roomNumber = $('#RoomNumber').val();
        CheckECheckinDocumentsExist(reservationCode);
    });
}

function CheckECheckinDocumentsExist(reservationCode) {

    $.ajax({
        url: "/ImperialHotel/CheckECheckinDocumentsExist/" + reservationCode,
        cache: false,
        type: "get",
        beforeSend: function (request) {
            $("#spinner").show();
        },
        complete: function () {
            $("#spinner").hide();
        },
        dataType: "text",
        contentType: "application/json",
        async: true,
        success: function (result) {
            if (result.toString().toUpperCase() == "true".toUpperCase()) {
                GetEChekinDocumentsForReservation(reservationCode);
            }
            else {
                window.ShowSnackBar('No documents found for the selected Reservation');
            }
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