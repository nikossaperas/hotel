$(document).ready(function () {

    var serviceType = window.GetUrlParameter("serviceType");

    window.BasicServiceRequestsMonitorHelpers = new Helpers(serviceType);

    //SetFirebaseListenerForAuthorizationStateChange();

    $("#monitorTitle").text(serviceType);
   
});

GetFormTitle(serviceType){

    if (serviceType == 'DoNotDisturbRequests')
        return "Do not Disturb Reqeusts";
    else return '';//TODO add the rest!
}

Helpers = function (serviceType) {

    this.ServiceType = serviceType;

}
