function DuplicateRow($url) {
    swal({
        title: "Your Item will be Duplicate!",
        text: "Are you sure to proceed?",
        type: "success",
        buttons: true,
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Duplicate My Item!",
        cancelButtonText: "I am not sure!",
        closeOnConfirm: false,
        closeOnCancel: false
    }).then((isConfirm) => {
        if (isConfirm) {
            $.ajax({
                type: "POST",
                url: $url,
                success: function (data) {
                    if (data == "Duplicated") {
                        swal("Item Duplicated!", "Your Item is Duplicated!", "success");
                        setTimeout(function () {
                            location.reload();
                        }, 500);
                    } else {
                        swal("Hurray", "Item is not Duplicated!", "error");
                    }

                }
            });

        } else {
            swal("Hurray", "Item is not Duplicated!", "error");
        }
    });

}

function DeleteRow($url) {
    swal({
        title: "Your Item will be deleted!",
        text: "Are you sure to proceed?",
        type: "warning",
        buttons: true,
        showCancelButton: true,
        cancelButtonColor: "#DD6B55",
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Remove My Item!",
        cancelButtonText: "I am not sure!",
        closeOnConfirm: false,
        closeOnCancel: false
    }).then((isConfirm) => {
        if (isConfirm) {
            $.ajax({
                type: "POST",
                url: $url,
                success: function (data) {
                    if (data == "Removed") {
                        setTimeout(function () {
                            location.reload();
                        }, 500);
                    } else {
                        swal("Item Removed!", "Your Item is removed!", "success");

                    }

                }
            });
            swal("Item Removed!", "Your Item is removed!", "success");

        } else {
            swal("Hurray", "Item is not removed!", "error");
        }
    });

}
function CancelReservation($url) {
    swal({
        title: "Your Item will be canceled!",
        text: "Are you sure to proceed?",
        type: "warning",
        buttons: true,
        showCancelButton: true,
        cancelButtonColor: "#DD6B55",
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Cancel My Item!",
        cancelButtonText: "I am not sure!",
        closeOnConfirm: false,
        closeOnCancel: false
    }).then((isConfirm) => {
        if (isConfirm) {
            $.ajax({
                type: "POST",
                url: $url,
                success: function (data) {
                    if (data == "canceled") {
                        setTimeout(function () {
                            location.reload();
                        }, 500);
                    } else {
                        swal("Item  canceled!", "Your Item is canceled!", "success");

                    }

                }
            });
            swal("Item canceled!", "Your Item is canceled!", "success");

        }
        else {
            swal("Hurray", "Item is not canceled!", "error");
        }
    });

}
$(function () {
    if ($('input.tag').length > 0) {
        $('input.tag').each(
            function (i, obj) {
                $(obj).selectize({
                    plugins: ['remove_button'],
                    persist: false,
                    createOnBlur: true,
                    create: true
                });
            });
    }
});