$(document).ready(function () {

    $("#btn-pass").click(function () {
        window.location = "/Reservations/New";
    });

    $("#btn-services").click(function () {
        window.location = "/HotelServicesAdministration/ServicesMonitor";
    });

    $("#btn-payments").click(function () {
        window.location = "/HotelServicesAdministration/PaymentsMonitor";
    });

    $("#btn-echeckin").click(function () {
        window.location = "/HotelServicesAdministration/ECheckIn";
    });

    $("#btn-comlpaints").click(function () {
        window.location = "/Complaints";
    });

});
