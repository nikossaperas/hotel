window.ShowSnackBar = function (message) {

    var x = $("#snackbar");
    x.text(message);
    x.addClass("show");
    setTimeout(function () { x.removeClass("show"); }, 3000);
}

window.ShowSnackBarAndHideAfter = function (message,hideafter) {

    var x = $("#snackbar");
    x.text(message);
    x.addClass("show");
    setTimeout(function () { x.removeClass("show"); }, hideafter);
}