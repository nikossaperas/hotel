$(document).ready(function () {

    var complaintReplied = $("#replayToComplaintReplied").val();

	var isReplied;

	if (complaintReplied != null && complaintReplied != undefined) {
		isReplied = true;
		window.ShowSnackBar('Complaint Replied');
		//Make the buttons gray
		$("#btnIgnore").css("background-color", "gray");
		$("#btnReply").css("background-color", "gray");
	}
	else {
		isReplied = false;
		//Make the buttons normal
		$("#btnIgnore").css("background-color", "#1B3147");
		$("#btnReply").css("background-color", "#1B3147");
	}

	window.ReplyToComplaintHelpers = new Helpers(isReplied);
});


Helper = function (isReplied) {

	this.IsReplied = isReplied;

}