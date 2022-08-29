$(document).ready(function () {

    $("#ComplaintsForm").on("submit", function (event) { event.preventDefault() });

    $("#backbutton").click(function () {
        window.location = "/Reception/Menu";
    });

    GetAllComplaints();

});

function GetAllComplaints() {

}