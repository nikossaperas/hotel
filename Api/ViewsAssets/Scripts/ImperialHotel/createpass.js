$(document).ready(function () {

	$("#GetQRCodeForm").on("submit", function (event) { event.preventDefault() });

	$("#getReservationCodeFormClear").click(function () {
		SubmitForReservationCodeClear();
	});

	$("#GetReservationCodeFormPrint").click(function () {
		PrintQRCode();
	});

	$("#GetQRCodeBtn").click(function () {
		GetQRCode();
	});


	$("#backbutton").click(function () {
		window.location = "/ImperialHotel/Reception/Menu";
	});

	var datepickerOptions = {
		dateFormat: "dd/mm/yy",
		firstDay: 1
	};

	$("#CheckInDate").datepicker(datepickerOptions);
	$("#CheckOutDate").datepicker(datepickerOptions);
});

function PrintQRCode() {

	$("#ReservatinoCodeWrapper").dialog("close");
	$('#GetReservationCodeFormPrint').hide();

	var mywindow = window.open('', 'PRINT', 'height=400,width=600');

	mywindow.document.write('<html><head><title>' + document.title + '</title>');
	mywindow.document.write("</head><body style='width: 100%; text-align: center'>");
	mywindow.document.write("<br/><h1>" + document.title + '</h1>');
	
	mywindow.document.write($('#ReservatinoCodeWrapper').html());
	mywindow.document.write('</body></html>');

	mywindow.document.close(); // necessary for IE >= 10
	mywindow.focus(); // necessary for IE >= 10*/

	document.title = "";

	mywindow.print();
	mywindow.close();

	return true;
}

function SubmitForReservationCodeClear() {

	$('#CheckInDate').val('');
	$('#CheckOutDate').val('');
	$('#Email').val('');
	$('#RoomNumber').val('');
	$("#ReservatinoCodeLabel").html('');
	$("#GetReservationCodeFormPrint").hide();
	$("#ReservatinoCodeImage").attr("src", ("/Images/ImperialHotel/QRCodes/QRCodeTemplate.svg"));

}

function GetQRCode() {

	$("#ReservatinoCodeLabel").text('');
	$("#ReservatinoCodeImage").attr("src", ("/Images/ImperialaHotel/QRCodes/QRCodeTemplate.svg"));
	$("#RetReservationCodeFormPrint").hide();

	var createReservationCodeModel = {
		CheckInDate: $('#CheckInDate').val(),
		CheckOutDate: $('#CheckOutDate').val(),
		EMail: $('#EMail').val(),
		RoomNumber: $('#RoomNumber').val(),
	};	

	if (createReservationCodeModel.CheckInDate.trim() === "" || createReservationCodeModel.CheckOutDate.trim() === "") {
		alert("Check in and Check out dates are required");
		return;
	}

	if (createReservationCodeModel.RoomNumber.trim() === "") {
		alert("Room Number is required");
		return;
	}


	$.ajax({
		url: "/ImperialHotel/Reservations/GetQRCode/",
		cache: false,
		type: "post",
		data: JSON.stringify(createReservationCodeModel),
		beforeSend: function (request) {
			request.setRequestHeader("PartnerToken", Cookies.get("PartnerToken"));
		},
		dataType: "text",
		contentType: "application/json",
		async: true,
		success: function (result) {

			var resultJsonObject = $.parseJSON(result);

			if (!resultJsonObject.Success) {
				$("#ReservatinoCodeLabel").text(resultJsonObject.ErrorMessage);
				return;
			}
			
			$("#ReservatinoCodeImage").attr("src", ("/Images/ImperialHotel/QRCodes/" + resultJsonObject.ReservationCode + ".png"));
			$("#QRCodeLabel").html(
				"Scan the " + "<span style='color:#990000'>QR code" + "</span>" + " above to download our application."
				+ "<br />"
				+ "Alternatively, find our application " + window.HotelName +" in App Store or Google Play."
				+ "<br />"
				+ "<br />"
				+ "Within the app, scan the " + "<span style='color:#990000'>QR code" + "</span>" + "<span style='color:#000000'> again or</span>"
				+ "<br />"
				+ " use the code: " + "<span style='color:#990000'> " + resultJsonObject.ReservationCode + "</span>" + " to verify your reservation."
				+ "<br />"
				+ "<br />"
				+ "Your can use our services until: " + $('#CheckOutDate').val()
			);

			$('#GetReservationCodeFormPrint').show();
			$("#ReservatinoCodeWrapper").dialog({
				draggable: false,
				minWidth: 350
			});

			$('#CheckInDate').val('');
			$('#CheckOutDate').val('');
			$('#EMail').val('');
			$('#RoomNumber').val('');

		},
		statusCode: {
			401: function () {
				window.location = "/ImperialHotel/Reception/LogIn";
			}
		},
		error: function (error) {
			$("#ReservatinoCodeLabel").text("An error occured - Please try again later");
			console.log(error);
		}
	});
}
