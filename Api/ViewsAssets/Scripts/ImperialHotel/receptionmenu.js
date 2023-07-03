$(document).ready(function () {

    $("#btn-pass").click(function () {
        window.location = "/HotelServicesAdministration/CreatePass";
    });

    $("#btn-services").click(function () {
        window.location = "/HotelServicesAdministration/ServicesMonitor";
    });

    $("#btn-payments").click(function () {
        window.location = "/HotelServicesAdministration/PaymentsMonitor";
    });

    $("#btn-echeckin").click(function () {
        window.location = "/HotelServicesAdministration/ECheckInMonitor";
    });

    $("#btn-comlpaints").click(function () {
        window.location = "/HotelServicesAdministration/Complaints";
    });

});
