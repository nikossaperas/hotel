$(document).ready(function () {

	$("#GetQRCodeForm").on("submit", function (event) { event.preventDefault() });

	$("#GetQRCodeBtn").click(function () {

		GetQRCode();
	});

});

function GetQRCode() {

	$.ajax({
		url: "/Reception/GetQRCode/",
		cache: false,
		type: "post",
		data: JSON.stringify(''),
		beforeSend: function (request) {
			request.setRequestHeader("PartnerToken", Cookies.get("PartnerToken"));
		},
		dataType: "text",
		contentType: "application/json",
		async: true,
		success: function (result) {
			
		},
		error: function (error) {
			console.log(error);
		}
	});
}
