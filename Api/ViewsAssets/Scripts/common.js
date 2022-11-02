window.Domain = "saperasnikos-002-site1.itempurl.com";
window.HotelName = "Anatolia Hotel";
window.MykonosCenterLatitude = 37.451182;
window.MykonosCenterLongitude = 25.387066;

window.GetUrlParameter = function (name) {

    url = window.location.href;

    name = name.replace(/[\[\]]/g, '\\$&');
    var regex = new RegExp('[?&]' + name + '(=([^&#]*)|&|#|$)'),
        results = regex.exec(url);
    if (!results) return null;
    if (!results[2]) return '';
    return decodeURIComponent(results[2].replace(/\+/g, ' '));
}