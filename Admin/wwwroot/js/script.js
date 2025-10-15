$(document).ready(function () {
    //init menu
    $(".sidebar-menu").metisMenu({
        preventDefault: false,
    });

    // menu scroll
    $(".fixed .sidebar-scroll").slimScroll({
        height: "auto",
        position: "left",
    });

    //SVG converter
    var mySVGsToInject = document.querySelectorAll("img.svg");
    SVGInjector(mySVGsToInject);

    //Menu Trigger Btn
    $(".menu-btn button").on("click", function () {
        if ($("body").hasClass("mini-menu")) {
            $("body").removeClass("mini-menu");
            $("body").addClass("menu-resize");
            setTimeout(function () {
                $("body").removeClass("menu-resize");
            }, 400);
        } else {
            $("body").addClass("mini-menu");
        }
    });


    $.validator.setDefaults({
        ignore: [],
        // any other default options and/or rules
    });


    //date range picker
    var start = moment().subtract(30, "days");
    var end = moment();
    $('input[name="dates"]').daterangepicker({
        startDate: start,
        endDate: end,
        locale: {
            format: "YYYY-MM-DD",
        },
    });

    //date SINGLE picker
    $('input[name="single-date"]').daterangepicker({
        singleDatePicker: true,
        locale: {
            format: "YYYY-MM-DD",
        },
    });

   // menu active link
    var title =
        $(".title-data").data("main") != null && $(".title-data").data("main") != ""
            ? $(".title-data").data("main")
            : $(".title-data").text();

    // Check if the page is "Home" or title is empty
    if (title === "Home" || title === "")
    {
        $(".sidebar .sidebar-menu li").removeClass("active");
    } 
    else
    {
        var $this = $(".sidebar .sidebar-menu li a span:contains(" + title + ")");
        var all = $(".sidebar .sidebar-menu li");

        all.removeClass("active");
        $this.parents("li").addClass("active");
        $this.parents("li").find("a.has-arrow").attr("aria-expanded", "true");
        $this.parents("li ul").addClass("mm-show");
        var breadcrumb = $(".breadcrumb");
        $this.parents("li").each(function ()
        {
            var element = $(this).find("a").first().text();
            var elementHref = $(this).first().find("a").first().attr("href");
            $(
                '<li class="breadcrumb-item" aria-current="page"><a href="' +
                elementHref +
                '">' +
                element +
                "</a></li>"
            ).insertAfter(breadcrumb.find("li:first"));
        });
    }


    //datetime picker

    $(".datetimepicker").datetimepicker({

        icons: {
            time: "fa fa-clock-o",
            date: "fa fa-calendar",
            up: "fa fa-chevron-up",
            down: "fa fa-chevron-down",
            previous: "fa fa-angle-left",
            next: "fa fa-angle-right",
            today: "fa fa-circle-thin",
            clear: "fa fa-trash",
            close: "fa fa-minus",
        },
    });
    $('.multidateSeparator').datepicker({
        startDate: '0',
        calendarWeeks: true,
        todayHighlight: true,
    });
    $('#DateFrom').on("change", function () {
        //when chosen from_date, the end date can be from that point forward
        var startVal = $('#DateFrom').val();
        $('#DateTo').data('datepicker').setStartDate(startVal);
    });
    $('#DateTo').on("change", function () {
        //when chosen end_date, start can go just up until that point
        var endVal = $('#DateTo').val();
        $('#DateFrom').data('datepicker').setEndDate(endVal);
    });
    $('.dateSeparator').datepicker({
        startDate: '0',
        todayHighlight: true

    });

    //bootstrap select
    $(".bootstrap-select").selectpicker();

    //select2 select
    $(".select2").select2({
        theme: "bootstrap4",
    });

    //selectize
    $(".selectize").selectize({
        plugins: ["remove_button"],
        delimiter: ",",
        persist: false,
        create: function (input) {
            return {
                value: input,
                text: input,
            };
        },
    });

    //Jquery Steps
    $(".wizard").steps({
        headerTag: ".w-title",
        bodyTag: ".w-body",
        transitionEffect: "fade",
        titleTemplate: '<span class="number">#index#</span> #title#',
        // enableAllSteps: true,
    });

    //touchspin
    $(".touchspin").TouchSpin({
        buttondown_class: "btn btn-secondary",
        buttonup_class: "btn btn-secondary",
    });

    //lightGallery
    const openImgs = $("[id*=btn__imgs_]");
    $(".lightGallery").lightGallery();
    if (openImgs.length > 0) {
        openImgs.on("click", function () {
            $(this).parents(".pending").find("li[id*=firstImage_]").trigger("click");
        });
    }

    // bootstrap borthday
    if ($(".birthdate.en").length > 0) {
        $(".birthdate.en").bootstrapBirthday({
            widget: {
                wrapper: {
                    tag: "div",
                    class: "birthdate row",
                },
                wrapperYear: {
                    use: true,
                    tag: "span",
                    class: "col",
                },
                wrapperMonth: {
                    use: true,
                    tag: "span",
                    class: "col",
                },
                wrapperDay: {
                    use: true,
                    tag: "span",
                    class: "col",
                },
                selectYear: {
                    name: "birthday[year]",
                    class: "form-control input-sm",
                },
                selectMonth: {
                    name: "birthday[month]",
                    class: "form-control input-sm",
                },
                selectDay: {
                    name: "birthday[day]",
                    class: "form-control input-sm",
                },
            },
            text: {
                dateFormat: "littleEndian",
                year: "Year",
                month: "Month",
                day: "Day",
                months: {
                    short: [
                        "Jan",
                        "Feb",
                        "Mar",
                        "Apr",
                        "May",
                        "Jun",
                        "Jul",
                        "Aug",
                        "Sep",
                        "Oct",
                        "Nov",
                        "Dec",
                    ],
                    long: [
                        "January",
                        "February",
                        "March",
                        "April",
                        "May",
                        "June",
                        "July",
                        "August",
                        "September",
                        "October",
                        "November",
                        "December",
                    ],
                },
            },
        });
    }
    if ($(".birthdate.ar").length > 0) {
        $(".birthdate.ar").bootstrapBirthday({
            widget: {
                wrapper: {
                    tag: "div",
                    class: "row",
                },
                wrapperYear: {
                    use: true,
                    tag: "span",
                    class: "col",
                },
                wrapperMonth: {
                    use: true,
                    tag: "span",
                    class: "col",
                },
                wrapperDay: {
                    use: true,
                    tag: "span",
                    class: "col",
                },
                selectYear: {
                    name: "birthday[year]",
                    class: "form-control input-sm",
                },
                selectMonth: {
                    name: "birthday[month]",
                    class: "form-control input-sm",
                },
                selectDay: {
                    name: "birthday[day]",
                    class: "form-control input-sm",
                },
            },
            text: {
                dateFormat: "littleEndian",
                year: "Ø³ÙØ©",
                month: "ØŽÙØ±",
                day: "ÙÙÙ",
                months: {
                    short: [
                        "ÙÙØ§ÙØ±",
                        "ÙØšØ±Ø§ÙØ±",
                        "ÙØ§Ø±Ø³",
                        "Ø§ØšØ±ÙÙ",
                        "ÙØ§ÙÙ",
                        "ÙÙÙÙÙ",
                        "ÙÙÙÙÙ",
                        "Ø§ØºØ³Ø·Ø³",
                        "Ø³ØšØªÙØšØ±",
                        "Ø§ÙØªÙØšØ±",
                        "ÙÙÙÙØšØ±",
                        "Ø¯ÙØ³ÙØšØ±",
                    ],
                    long: [
                        "ÙÙØ§ÙØ±",
                        "ÙØšØ±Ø§ÙØ±",
                        "ÙØ§Ø±Ø³",
                        "Ø§ØšØ±ÙÙ",
                        "ÙØ§ÙÙ",
                        "ÙÙÙÙÙ",
                        "ÙÙÙÙÙ",
                        "Ø§ØºØ³Ø·Ø³",
                        "Ø³ØšØªÙØšØ±",
                        "Ø§ÙØªÙØšØ±",
                        "ÙÙÙÙØšØ±",
                        "Ø¯ÙØ³ÙØšØ±",
                    ],
                },
            },
        });
    }

});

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
                    setTimeout(function () {
                        location.reload();

                    }, 500);
                }
            });
            swal("Item Removed!", "Your Item is removed!", "success");

        } else {
            swal("Hurray", "Item is not removed!", "error");
        }
    });

}

function ConfirmRow($url, $this) {
    $($this).find("i").removeClass("d-none");
    $($this).addClass("disabled");

    swal({
        title: "Your request will be Confirm and send to Odoo!",
        text: "Are you sure to proceed?",
        type: "success",
        buttons: true,
        showCancelButton: true,
        cancelButtonColor: "#DD6B55",
        confirmButtonColor: "#DD6B55",
        confirmButtonText: "Confirm Request!",
        cancelButtonText: "I am not sure!",
        closeOnConfirm: false,
        closeOnCancel: false
    }).then((isConfirm) => {
        if (isConfirm) {
            $.ajax({
                type: "POST",
                url: $url,
                success: function (data) {
                    $($this).find("i").addClass("d-none");
                    $($this).removeClass("disabled");


                    if (data === "success"){

                        swal("Item Confirmed!", "Your request is confirmed!", "success");

                        setTimeout(function () {
                            location.reload();

                        }, 500);
                    }

                    if (data !== "success" && data.status === "failed"){
                        var message = data.message;
                        swal("Oops", message, "error");
                    }

                }
            });

        } else {
            $($this).find("i").addClass("d-none");
            $($this).removeClass("disabled");

            swal("Hurray", "Item is not confirmed!", "error");
        }
    });

}
function CancelRow($url, $this) {
    $($this).find("i").removeClass("d-none");
    $($this).addClass("disabled");

    swal({
        title: "Your request will be cancel!",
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
                    $($this).find("i").addClass("d-none");
                    $($this).removeClass("disabled");


                    swal("Item Canceled!", "Your request is canceled!", "success");

                    setTimeout(function () {
                        location.reload();

                    }, 500);
                }
            });

        } else {
            $($this).find("i").addClass("d-none");
            $($this).removeClass("disabled");

            swal("Hurray", "Item is not canceled!", "error");
        }
    });

}

//$("img").on("error", function () {
//    var resize = $(this).attr("src").split("?")[1];
//    $(this).attr(
//        "src",
//        "/images/placeholder.png" +
//        (resize != null ? "?" + resize : "?w=500&h=500&mode=crop&scale=both")
//    );
//    $(this).addClass("img-fluid");
//});


function Copy(text) {

    navigator.clipboard.writeText(text)
        .then(() => {
            console.log('Text copied to clipboard');

            alertify.success("Text copied to clipboard")
        })
        .catch(err => {
            // This can happen if the user denies clipboard permissions:
            console.error('Could not copy text: ', err);
            alertify.error("Could not copy text")

        });

}

if ($('.add__new__shift')) {
    $('.add__new__shift').on('click', function () {
        $(this).next().append(`
                <div class="another__shift">
                    <hr class="my-2" />
                    <div class="title">Another shift</div>
                    <div class="form-group mt-2 mb-3">
                        <label class=" col-form-label">From: </label>
                        <div class="input-group">
                            <input type="text" class="form-control datetimepicker" data-date-format="h:mm a"
                                placeholder="7:47 pm" >
                        </div>
                    </div>
                    <div class="form-group">
                        <label class=" col-form-label">To: </label>
                        <div class="input-group">
                            <input type="text" class="form-control datetimepicker" data-date-format="h:mm a"
                                placeholder="7:47 pm" >
                        </div>
                    </div>
                    <a href='javascript:void(0)' class="btn btn-secondary btn-sm delete__shift w-100">Delete<a>
                </div>
            `)
    });
    $(document).on('click', '.delete__shift', function () {
        $(this).parents('.another__shift').remove()
    });
    $('.delete__shift').click();
    $('.avaliable__table__dates input[type="checkbox"]').change(function () {
        loadDayTime(this)
    })

    //datetime picker 
    $('.datetimepicker').datetimepicker({
        icons: {
            time: 'fa fa-clock-o',
            date: 'fa fa-calendar',
            up: 'fa fa-chevron-up',
            down: 'fa fa-chevron-down',
            previous: 'fa fa-angle-left',
            next: 'fa fa-angle-right',
            today: 'fa fa-circle-thin',
            clear: 'fa fa-trash',
            close: 'fa fa-minus'
        }
    });
}
$('[id$=Available]:checked').each(function () {
    loadDayTime(this)
})

function loadDayTime($this) {
    if ($this.checked) {
        $($this).parents('td').find('.time__data').fadeOut()
    } else {
        $($this).parents('td').find('.time__data').fadeIn()
    }

}
$('#startDate,#endDate').datetimepicker({
    useCurrent: false,
    minDate: moment(),
    format: "YYYY/MM/DD",
    icons: {
        time: 'fa fa-clock-o',
        date: 'fa fa-calendar',
        up: 'fa fa-chevron-up',
        down: 'fa fa-chevron-down',
        previous: 'fa fa-angle-left',
        next: 'fa fa-angle-right',
        today: 'fa fa-circle-thin',
        clear: 'fa fa-trash',
        close: 'fa fa-minus'
    }
});

$("#datepickerMenu").datetimepicker({
    inline: true,
    sideBySide: true,
    keepOpen: true,
    format: 'YYYY-MM-DD',
    icons: {
        time: 'fa fa-clock-o',
        date: 'fa fa-calendar',
        up: 'fa fa-chevron-up',
        down: 'fa fa-chevron-down',
        previous: 'fa fa-angle-left',
        next: 'fa fa-angle-right',
        today: 'fa fa-circle-thin',
        clear: 'fa fa-trash',
        close: 'fa fa-minus'
    }
});

$('#startDate').datetimepicker().on('dp.change', function (e) {
    var incrementDay = moment(new Date(e.date));
    incrementDay.add(-1, 'days');
    $('#endDate').data('DateTimePicker').minDate(incrementDay);
    $(this).data("DateTimePicker").hide();
});

$('#endDate').datetimepicker().on('dp.change', function (e) {
    var decrementDay = moment(new Date(e.date));
    decrementDay.subtract(1, 'days');
    $('#startDate').data('DateTimePicker').maxDate(decrementDay);
    $(this).data("DateTimePicker").hide();
});
