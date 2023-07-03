$(document).ready(function () {

	$("#ReplyToComplaintForm").on("submit", function (event) { event.preventDefault() });

	$("#backbutton").click(function () {
		window.location = "/ImperialHotel/HotelServicesAdministration/Complaints";
	});

	var complaintId = $("#replayToComplaintComplaintId").val();
	var complaintStatus = $("#replayToComplaintStatus").val();

	var isReplied;

	if (complaintStatus === "Replied") {
		isReplied = true;
		window.ShowSnackBar('Complaint Replied');
	}
	else if (complaintStatus === "Ignored") {
		isReplied = true;
		window.ShowSnackBar('Complaint Ignored');
	}
	else {
		isReplied = false;
	}

	window.ReplyToComplaintHelpers = new Helper(isReplied, complaintId);

	if (window.ReplyToComplaintHelpers.IsReplied)
		window.ReplyToComplaintHelpers.DisableButtons();
	else
		window.ReplyToComplaintHelpers.EnableButtons();

	$("#btnIgnore").on('click', function (event) {

		if (window.ReplyToComplaintHelpers.IsReplied)
			return;

		var complaintId = window.ReplyToComplaintHelpers.ComplaintId;
		var reply = "";
		var status = "Ignored";
		var spinner = "spinnerignore";

		ReplyToComlaint(complaintId, reply, status, spinner);

	});

	$("#btnReply").on('click', function (event) {

		if (window.ReplyToComplaintHelpers.IsReplied)
			return;

		var complaintId = window.ReplyToComplaintHelpers.ComplaintId;
		var reply = $("#replayToComplaintFormReply").val();
		var status = "Replied";
		var spinner = "spinnerreply";

		ReplyToComlaint(complaintId, reply, status, spinner);

	});

});


Helper = function (isReplied, complaintId) {
	this.IsReplied = isReplied;
	this.ComplaintId = complaintId;

	this.DisableButtons = function () {
		$("#btnIgnore").css("background-color", "gray");
		$("#btnReply").css("background-color", "gray");
	};

	this.EnableButtons = function () {
		$("#btnIgnore").css("background-color", "#1B3147");
		$("#btnReply").css("background-color", "#1B3147");
	};
}

ComplaintReponse = function (complaintId, reply, status) {
	this.ComplaintId = complaintId;
	this.Reply = reply;
	this.Status = status;
}

function ReplyToComlaint(complaintId, reply, status, spinnerId) {
	try {

		var respondToComplaintUrl = "/ImperialHotel/RespondToComplaint";
		var complaintResposne = new ComplaintReponse(complaintId, reply, status);

		$.ajax({
			url: respondToComplaintUrl,
			cache: false,
			type: "post",
			contentType: "application/json",
			async: true,
			retryLimit: 10,
			data: JSON.stringify(complaintResposne),
			beforeSend: function (request) {
				$("#" + spinnerId).show();
			},
			success: function (result) {
				$("#" + spinnerId).hide();
				window.ShowSnackBar('Complaint ' + status);
				window.ReplyToComplaintHelpers.DisableButtons();
			},			 
			error: function (error) {
				$("#" + spinnerId).hide();
				window.ShowSnackBar('An error occured. Please try again later.');
				console.log(error);
			}
		});
	}
	catch (error) {
		$("#" + spinnerId).hide();
		console.log(error);
	}
	finally {

	}
}