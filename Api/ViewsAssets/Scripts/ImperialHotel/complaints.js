$(document).ready(function () {

    window.ComplaintsHelpers = new Helpers();

    $("#ComplaintsForm").on("submit", function (event) { event.preventDefault() });

    $("#backbutton").click(function () {
        window.location = "/ImperialHotel/Reception/Menu";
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

Complaint = function (id, roomNumber, created, status, message) {
    this.Id = id;
    this.RoomNumber = roomNumber;
    this.Created = created;
    this.Status = status;
    this.Message = message;
    this.ImageFileName = "Right_Arrow.svg";
};

function GetAllComplaints() {

    $.ajax({
        url: "/ImperialHotel/Complaints/All",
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
                window.ComplaintsHelpers.AddComplaint(new Complaint(resultJsonObject[i].Id, resultJsonObject[i].RoomNumber, resultJsonObject[i].Created, resultJsonObject[i].Status, resultJsonObject[i].Message));
            }

            RenderComplaints();

            BindItemsClickEvent();
        },
        statusCode: {
            401: function () {
                window.location = "/ImperialHotel/Reception/LogIn";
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
        let template = { 'html': '<div class="tablerowwrapper"><div class="tablerow"> <div class="tablecellone"> <div class="tablecellwrapper"> <div class="displayitem displayitembold">Room Number:${RoomNumber} - At ${Created} - ${Status} </div> <div class="displayitem displayitembold">${Message}</div> </div> </div> <div class="tablecelltwo"> <div class="tablecellwrapper"> <div class="displayitem"> <img id="replytocomplaint-${Id}" class="replytocomplaint" src="../../Images/ImperialHotel/General/${ImageFileName}" alt="" width="50" height="50"> </div> </div> </div> </div></div>' };
        $('#ComplaintsTable').json2html(JSON.stringify(complaints), template);

        BindItemsClickEvent();
    }
    else {
        window.ShowSnackBar('No Complaints');
    }   
}

function BindItemsClickEvent() {

    $(".replytocomplaint").off('click').on('click', function (event) {

        var complaintId = event.target.id.replace("replytocomplaint-","");

        window.location = "/ImperialHotel/HotelServicesAdministration/ReplyToComplaint/" + complaintId;

    });

}