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

});

function PrintQRCode() {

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
	$("#ReservatinoCodeImage").attr("src", ("http://www.ilianthoshouses.com/Images/QRImages/QRCodeTemplate.svg"));

}

function GetQRCode() {

	$("#ReservatinoCodeLabel").text('');
	$("#ReservatinoCodeImage").attr("src", ("http://www.ilianthoshouses.com/Images/QRImages/QRCodeTemplate.svg"));
	$("#RetReservationCodeFormPrint").hide();

	var createReservationCodeModel = {
		CheckInDate: $('#CheckInDate').val(),
		CheckOutDate: $('#CheckOutDate').val(),
		EMail: $('EMail').val(),
		RoomNumber: $('RoomNumber').val(),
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
		url: "/Reservations/GetQRCode/",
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

			var checkout = new Date($('#CheckOutDate').val());
			var year = checkout.getFullYear();
			var month = checkout.getMonth() + 1;
			var day = checkout.getDate();

			var checkoutString = day + "/" + month + "/" + year;

			$("#ReservatinoCodeImage").attr("src", ("http://www.ilianthoshouses.com/Images/QRImages/" + result + ".png"));
			$("#ReservatinoCodeLabel").html(
				"Scan the " + "<span style='color:#990000'>QR code" + "</span>" + " above to download our application."
				+ "<br />"
				+ "Alternatively, find our application  'Ilianthos Houses'  in App Store or Google Play."
				+ "<br />"
				+ "<br />"
				+ "Within the app, scan the " + "<span style='color:#990000'>QR code" + "</span>" + "<span style='color:#000000'> again or</span>"
				+ "<br />"
				+ " use the code: " + "<span style='color:#990000'> " + result + "</span>" + " to verify your reservation."
				+ "<br />"
				+ "<br />"
				+ "Your can use our services until: " + checkoutString
			);
			$("#GetReservationCodeFormPrint").show();

			$('#CheckInDate').val('');
			$('#CheckOutDate').val('');
			$('#EMail').val('');
			$('#RoomNumber').val('');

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
