$(document).ready(function () {

    window.ComplaintsHelpers = new Helpers();

    $("#ComplaintsForm").on("submit", function (event) { event.preventDefault() });

    $("#backbutton").click(function () {
        window.location = "/Reception/Menu";
    });

    GetAllComplaints();

});


Helpers = function () {

    this.Complaints = [];

    this.GetComplaints = function () { 
        return this.Complaints;
    }

    this.AddComplaint = function(complaint){
        this.Complaints.push(complaint);
    }
};

Complaint = function (roomNumber, created, status, message) {
    this.RoomNumber = roomNumber;
    this.Created = created;
    this.Status = status;
    this.Message = message;
    this.ImageFileName = "Right_Arrow.svg";
};

function GetAllComplaints() {

    $.ajax({
        url: "/Complaints/All",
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

            var resultJsonObject = $.parseJSON(result);
            for (var i = 0; i < resultJsonObject.length; i++) {
                window.ComplaintsHelpers.AddComplaint(new Complaint(resultJsonObject[i].RoomNumber, resultJsonObject[i].Created, resultJsonObject[i].Status, resultJsonObject[i].Message));
            }

            RenderComplaints();

            BindItemsClickEvent();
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

function RenderComplaints() {

    var complaints = window.ComplaintsHelpers.GetComplaints();

    if (complaints.length > 0) {
        let template = { 'html': '<div class="tablerowwrapper"><div class="tablerow"> <div class="tablecellone"> <div class="tablecellwrapper"> <div class="displayitem displayitembold">Room Number:${RoomNumber} - At ${Created} - ${Status} </div> <div class="displayitem displayitembold">${Message}</div> </div> </div> <div class="tablecelltwo"> <div class="tablecellwrapper"> <div class="displayitem"> <img src="../../Images/General/${ImageFileName}" alt="" width="50" height="50"> </div> </div> </div> </div></div>' };
        $('#ComplaintsTable').json2html(JSON.stringify(complaints), template);
    }
    else {
        window.ShowSnackBar('No Complaints');
    }   
}

function BindItemsClickEvent() {



}