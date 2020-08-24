$(document).ready(function () {

	$("#GetQRCodeForm").on("submit", function (event) { event.preventDefault() });

	$("#GetQRCodeBtn").click(function () {

		GetQRCode();
	});

});

function GetQRCode() {
	
	var createReservationCodeModel = {
		CheckInDate: $('#CheckInDate').val(),
		CheckOutDate: $('#CheckOutDate').val()
	};	

	$.ajax({
		url: "/Reservations/GetQRCode/",
		cache: false,
		type: "post",
		data: JSON.stringify(createReservationCodeModel),
		beforeSend: function (request) {
			request.setRequestHeader("PartnerToken", Cookies.get("PartnerToken"));
			request.setRequestHeader("LogInId", Cookies.get("LogInId"));
		},
		dataType: "text",
		contentType: "application/json",
		async: true,
		success: function (result) {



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
