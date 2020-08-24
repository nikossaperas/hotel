$(document).ready(function () {

	Cookies.remove("LogInId");
	Cookies.remove("PartnerToken");

	$("#LogInForm").on("submit", function (event) { event.preventDefault() });

	$("#LoginBtn").click(function () {
		$('#LoginErrorLabel').text('');
		LogIn();
	});

});

function LogIn() {
	
	var logInModel = {
		Email: $('#Email').val(),
		Password: $('#Password').val()
	};

	if (logInModel.Email.trim() === "" || logInModel.Password.trim() === "") {
		alert("Email and Password are required");
		return;
	}
	
	$.ajax({
		url: "/Reception/RequestLogIn/",
		cache: false,
		type: "post",
		data: JSON.stringify(logInModel),
		dataType: "text",
		contentType: "application/json",
		async: true,
		success: function (result) {

			var resultJsonObject = $.parseJSON(result);
		
			if (!resultJsonObject.Success) {
				$("#LoginErrorLabel").text(resultJsonObject.ErrorMessage);
				return;
			} else {
				window.location = "/Reception/Reservations/" + resultJsonObject.LogInId;
			}
		},
		error: function (error) {
			console.log(error);
		}
	});
}