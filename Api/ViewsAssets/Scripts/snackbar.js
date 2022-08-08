window.ShowSnackBar = function (message) {

    var x = $("#snackbar");
    x.text(message);
    x.addClass("show");
    setTimeout(function () { x.removeClass("show"); }, 3000);
}
