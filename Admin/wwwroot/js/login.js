

//Recaptcha generate token with each form load
//function reloadloadRecaptcha() {
//    if (typeof grecaptcha !== "undefined") {
//        var inb = document.getElementById("g_k").getAttribute("data-sk");
//        console.log(inb);
//        grecaptcha.ready(function () {
//            grecaptcha
//                .execute(inb, {
//                    action: "homepage",
//                })
//                .then(function (token) {
//                    if ($("#g-recaptcha-response").length > 0) {
//                        console.log(token);

//                        document.getElementById("g-recaptcha-response").value = token;
//                    }
//                });
//        });
//    }
//}

//$(function (){
//    reloadloadRecaptcha()
//});