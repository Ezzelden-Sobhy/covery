"use strict";

document.addEventListener("DOMContentLoaded", function () {
    const allImages = document.querySelectorAll("img");

    allImages.forEach(function (img) {
        if (!img.hasAttribute("loading")) {
            img.setAttribute("loading", "lazy");
        }
    });
});
function CreateRow(url, data, lang) {
    const messages = {
        en: {
            title: "Create this item?",
            text: "Do you want to create this item? Please confirm.",
            successTitle: "Item Created!",
            successText: "Your item has been created successfully.",
            errorTitle: "Error",
            errorText: "There was an issue creating the item.",
        },
        ar: {
            title: "إنشاء هذا العنصر؟",
            text: "هل تريد إنشاء هذا العنصر؟ يرجى التأكيد.",
            successTitle: "تم إنشاء العنصر!",
            successText: "تم إنشاء العنصر الخاص بك بنجاح.",
            errorTitle: "خطأ",
            errorText: "كانت هناك مشكلة في إنشاء العنصر.",
        },
    };

    const selectedMessages = messages[lang] || messages.en;

    Swal.fire({
        title: selectedMessages.title,
        text: selectedMessages.text,
        icon: "info",
        showConfirmButton: false,
        allowOutsideClick: false,
        didOpen: () => {
            Swal.showLoading();
        },
    });

    // Make AJAX request to create the product
    $.ajax({
        type: "POST",
        url: url,
        data: JSON.stringify(data),
        contentType: "application/json",
        success: function (response) {
            Swal.fire(
                selectedMessages.successTitle,
                selectedMessages.successText,
                "success"
            ).then(() => {
                location.reload(); // Reload the page after successful creation
            });
        },
        error: function () {
            Swal.fire(
                selectedMessages.errorTitle,
                selectedMessages.errorText,
                "error"
            );
        },
    });
}

function DeleteRow(url, lang) {
    const messages = {
        en: {
            title: "Your Item will be deleted!",
            text: "Are you sure to proceed?",
            confirmButtonText: "Remove My Item!",
            cancelButtonText: "I am not sure!",
            itemRemoved: "Item Removed!",
            itemRemovedSuccess: "Your item has been removed.",
            error: "There was an issue removing the item.",
            cancelled: "Cancelled",
            itemSafe: "Your item is safe!",
        },
        ar: {
            title: "سيتم حذف عنصر!",
            text: "هل أنت متأكد من المضي قدمًا؟",
            confirmButtonText: "إزالة العنصر الخاص بي!",
            cancelButtonText: "لست متأكدًا!",
            itemRemoved: "تمت إزالة العنصر!",
            itemRemovedSuccess: "تمت إزالة العنصر الخاص بك.",
            error: "كانت هناك مشكلة في إزالة العنصر.",
            cancelled: "ألغيت",
            itemSafe: "العنصر الخاص بك آمن!",
        },
    };

    const selectedMessages = messages[lang] || messages.en;

    Swal.fire({
        title: selectedMessages.title,
        text: selectedMessages.text,
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#DD6B55",
        cancelButtonColor: "#3085d6",
        confirmButtonText: selectedMessages.confirmButtonText,
        cancelButtonText: selectedMessages.cancelButtonText,
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: "POST",
                url: url,
                success: function (response) {
                    Swal.fire(
                        selectedMessages.itemRemoved,
                        selectedMessages.itemRemovedSuccess,
                        "success"
                    ).then(() => {
                        location.reload();
                    });
                },
                error: function () {
                    Swal.fire("Error", selectedMessages.error, "error");
                },
            });
        } else {
            Swal.fire(selectedMessages.cancelled, selectedMessages.itemSafe, "info");
        }
    });
}

$(() => {
    const tooltipTriggerList = document.querySelectorAll(
        '[data-bs-toggle="tooltip"]'
    );
    const tooltipList = [...tooltipTriggerList].map(
        (tooltipTriggerEl) => new bootstrap.Tooltip(tooltipTriggerEl)
    );

    const bannerSlider = $(".banner__slider");
    if (bannerSlider.length > 0) {
        bannerSlider.slick({ arrows: false, dots: false, autoplay: true });
    }

    const bannerSliderAr = $(".banner__slider--ar");
    if (bannerSliderAr.length > 0) {
        bannerSliderAr.slick({
            arrows: false,
            dots: true,
            autoplay: true,
            rtl: true,
        });
    }

    const productsSlider = $(".products__slider");
    if (productsSlider.length > 0) {
        productsSlider.slick({
            slidesToShow: 7,
            slidesToScroll: 1,
            arrows: false,
            dots: true,
            responsive: [
                {
                    breakpoint: 1885,
                    settings: {
                        slidesToShow: 6,
                    },
                },
                {
                    breakpoint: 1550,
                    settings: {
                        slidesToShow: 5,
                    },
                },
                {
                    breakpoint: 1445,
                    settings: {
                        slidesToShow: 4,
                    },
                },
                {
                    breakpoint: 992,
                    settings: {
                        slidesToShow: 2,
                    },
                },
                {
                    breakpoint: 480,
                    settings: {
                        slidesToShow: 1,
                        slidesToScroll: 1,
                    },
                },
            ],
        });
    }

    const productsSliderAr = $(".products__slider--ar");
    if (productsSliderAr.length > 0) {
        productsSliderAr.slick({
            slidesToShow: 7,
            slidesToScroll: 1,
            arrows: true,
            dots: true,
            rtl: true,
            responsive: [
                {
                    breakpoint: 1885,
                    settings: {
                        slidesToShow: 6,
                    },
                },
                {
                    breakpoint: 1550,
                    settings: {
                        slidesToShow: 5,
                    },
                },
                {
                    breakpoint: 1442,
                    settings: {
                        slidesToShow: 4,
                    },
                },
                {
                    breakpoint: 992,
                    settings: {
                        slidesToShow: 2,
                    },
                },
                {
                    breakpoint: 480,
                    settings: {
                        slidesToShow: 1,
                        slidesToScroll: 1,
                    },
                },
            ],
        });
    }

    const seeMoreOptions = $(".see__more--options");
    if (seeMoreOptions.length > 0) {
        seeMoreOptions.on("click", function () {
            if ($(this).text() === "+ More" || $(this).text() === "+ المزيد") {
                $(this).text() === "+ More" && $(this).text("- Less");
                $(this).text() === "+ المزيد" && $(this).text("- الاقل");
            } else {
                $(this).text() === "- Less" && $(this).text("+ More");
                $(this).text() === "- الاقل" && $(this).text("+ المزيد");
            }

            $(this)
                .parents(".accordion-item")
                .find(".more__options--toggle")
                .slideToggle();
        });
    }

    const theiaSidebar = $(".theia__sidebar");
    if (theiaSidebar.length) {
        theiaSidebar.theiaStickySidebar({
            additionalMarginTop: 30,
        });
    }
    if ($(".slider__product--for").length > 0) {
        $(".slider__product--for").slick({
            slidesToShow: 1,
            slidesToScroll: 1,
            arrows: false,
            fade: false,
            asNavFor: ".slider__product--nav",
        });
        $(".slider__product--nav").slick({
            slidesToShow: 7,
            slidesToScroll: 1,
            asNavFor: ".slider__product--for",
            dots: false,
            arrows: true,
            centerMode: true,
            focusOnSelect: true,
            vertical: true,
            infinite: false, 
        });
    }

    // Apply the same for the AR version
    if ($(".slider__product--for--ar").length > 0) {
        $(".slider__product--for--ar").slick({
            slidesToShow: 1,
            slidesToScroll: 1,
            arrows: false,
            fade: false,
            asNavFor: ".slider__product--nav--ar",
            rtl: true,
        });
        $(".slider__product--nav--ar").slick({
            slidesToShow: 7,
            slidesToScroll: 1,
            asNavFor: ".slider__product--for--ar",
            dots: false,
            arrows: true,
            centerMode: true,
            focusOnSelect: true,
            vertical: true,
            infinite: false, 
        });
    }







    const loadReviews = $("#loadReviews");
    if (loadReviews.length > 0) {
        $(".reviews__accordion").css("display", "none");
        loadReviews.on("click", function () {
            if (
                $(this).text() === "See All Reviews" ||
                $(this).text() === "شاهد جميع المراجعات"
            ) {
                $(this).text() === "See All Reviews" &&
                    $(this).text("See Less Reviews");
                $(this).text() === "شاهد جميع المراجعات" &&
                    $(this).text("شاهد عدد أقل من المراجعات");
            } else {
                $(this).text() === "See Less Reviews" &&
                    $(this).text("See All Reviews");
                $(this).text() === "شاهد عدد أقل من المراجعات" &&
                    $(this).text("شاهد جميع المراجعات");
            }
            $(".reviews__accordion").slideToggle();
        });
    }

    for (const starRating of document.getElementsByClassName("star__rating")) {
        starRating.addEventListener("keydown", (e) => {
            let action;
            if (e.key === "ArrowRight" || e.key === "ArrowDown") {
                action = "next";
            } else if (e.key === "ArrowLeft" || e.key === "ArrowUp") {
                action = "previous";
            } else {
                return;
            }

            e.preventDefault();

            const inputs = Array.from(starRating.querySelectorAll("input"));

            for (let i = 0; i < inputs.length; i++) {
                if (document.activeElement === inputs[i]) {
                    let focusToIndex = action === "next" ? i - 1 : i + 1;
                    if (focusToIndex < 0) focusToIndex = inputs.length - 1;
                    if (focusToIndex >= inputs.length) focusToIndex = 0;

                    inputs[focusToIndex].focus();
                    inputs[focusToIndex].checked = true;
                    break;
                }
            }
        });
    }

    const dateTimePicker = $(".datetime__picker");
    if (dateTimePicker.length > 0) {
        dateTimePicker.datetimepicker({
            useCurrent: false,
            format: "hh:mm A",
        });
    }

    const btnFilter = $("#btnFilter");
    if (btnFilter.length > 0) {
        btnFilter.on("click", function () {
            $(".side__filter").addClass("active");
            $(".btn__close--side-filter").addClass("active");
            $("body").css("overflow-y", "hidden");
        });
    }

    const closeFilter = $("#closeSideFilter");
    closeFilter.on("click", function () {
        $(".side__filter").removeClass("active");
        $(".btn__close--side-filter").removeClass("active");
        $("body").css("overflow-y", "auto");
    });
});
