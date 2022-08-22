$(document).ready(function () {

    $("#btn-pass").click(function () {
        window.location = "/HotelServicesAdministration/CreatePass";
    });

    $("#btn-services").click(function () {
        window.location = "/HotelServicesAdministration/ServicesMonitor";
    });

    $("#btn-payments").click(function () {
        window.location = "/Payments/PaymentsMonitor";
    });

    $("#btn-echeckin").click(function () {
        window.location = "/HotelServicesAdministration/ECheckIn";
    });

    $("#btn-comlpaints").click(function () {
        window.location = "/Complaints";
    });

});
