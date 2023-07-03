$(document).ready(function () {

	Cookies.remove("PartnerToken");
	
	$("#LogInForm").on("submit", function (event) { event.preventDefault() });

	$("#LoginBtn").click(function () {
		$('#LoginErrorLabel').text(' ');
		LogIn();
	});

});

function LogIn() {
	
	var logInModel = {
		Email: $('#Email').val(),
		Password: $('#Password').val()
	};	

	if (logInModel.Email.trim() === '' || logInModel.Password.trim() === '') {
		return;
	}

	$('#LoginBtnLoading').show();

	$.ajax({
		url: "/ImperialHotel/Reception/RequestLogIn/",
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
				$('#LoginBtnLoading').hide();
				return;
			} else {
				//Change this on debug
				Cookies.set("PartnerToken", resultJsonObject.PartnerToken,{ secure: true, expires: 1 });
				window.location = "/ImperialHotel/Reception/Menu";
			}
		},
		error: function (error) {
			$('#LoginBtnLoading').hide();
			console.log(error);
		}
	});
}