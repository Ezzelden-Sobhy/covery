function showAlert(status, message)
{
    if (status === "error")
    {
        Swal.fire({
            icon: status,
            title: "Oops...",
            html: message,
            timer: 2000,
            timerProgressBar: true,
            showConfirmButton: false,
        });
    } else if (status === "success")
    {
        Swal.fire({
            icon: status,
            title: "Success!",
            html: "Send Successfully",
            timer: 2000,
            timerProgressBar: true,
            showConfirmButton: false,
        });
    } else
    {
        Swal.fire({
            icon: status,
            html: message,
            timer: 2000,
            timerProgressBar: true,
            showConfirmButton: false,
        });
    }
}

function restForm(formId)
{
    if ($("form#" + formId).length > 0)
    {
        document.getElementById(formId).reset();
        $(
            ".dz-preview.dz-processing.dz-success.dz-complete.dz-image-preview"
        ).remove();
        reloadRecaptcha();
    }
}

//Recaptcha generate token with each form load
//function reloadRecaptcha()
//{
    
//    if (typeof grecaptcha !== "undefined")
//    {
//        grecaptcha.ready(function ()
//        {
//            grecaptcha
//                .execute("6LcZ0owqAAAAACLtEXoLjSse1uklxEDKpZwl02bN", {
//                    action: "homepage",
//                })
//                .then(function (token)
//                {
//                    if ($("#g-recaptcha-response").length > 0)
//                    {
//                        document.getElementById("g-recaptcha-response").value = token;
//                    }
//                });
//        });
//    }
//}
function reloadRecaptcha() {
    setTimeout(function () {
        if ($('#g-recaptcha-response').length > 0) {
            if (typeof grecaptcha !== 'undefined') {
                grecaptcha.ready(function () {
                    grecaptcha.execute('6LcZ0owqAAAAACLtEXoLjSse1uklxEDKpZwl02bN', { 'action': 'homepage' }).then(function (token) {
                        if ($('#g-recaptcha-response').length > 0) {
                            document.getElementById('g-recaptcha-response').value = token;
                        }
                    });
                });
            }

        }
    }, 1000)

}


function loadFormScripts(formType)
{
    reloadRecaptcha();
    var btn = document.getElementById("form_btn");
    var form = document.getElementById(formType);
    $(btn).click(function ()
    {
        $(form).updateValidation();
        if ($(form).valid())
        {
            var data = jQuery("form" + "#" + formType).serialize();
            var token = $('input[name="__RequestVerificationToken"]').val();
            $("#InterestedError").text("");

            $.ajax({
                type: "POST",
                url: $(form).attr("action"),
                data: data,
                headers: {
                    'RequestVerificationToken': token
                },
                success: function (e)
                {
                    if (e.status == "failed")
                    {
                        showAlert(e.status, e.message);
                    } else if (e != null)
                    {
                        restForm(formType);
                        showAlert(e.status, e.message);
                        //redirectToHomePage();
                    }
                },
                error: function (xhr, status, error) {
                    console.error("AJAX Error:", status, error, xhr.responseText);
                    showAlert("error", "Something went wrong. Please try again.");
                }
            });
        }
    });
}

$.fn.updateValidation = function ()
{
    var $this = $(this);
    var form = $this.removeData("validator").removeData("unobtrusiveValidation");
    $.validator.unobtrusive.parse(form);
    return $this;
};
$(function ()
{
    loadFormScripts("formContact");
});
