
function initializeSubscriberForm(currentLanguage)
{
    $(document).ready(function ()
    {
        $('#formContact').on('submit', function (e)
        {
            e.preventDefault(); // Prevent page refresh
            var formData = $(this).serialize();

            $.ajax({
                url: `/Home/Subscribe?language=${currentLanguage}`,
                type: 'POST',
                data: formData,
                success: function (response)
                {
                    if (currentLanguage === 'ar')
                    {
                        // Arabic messages
                        if (response === "Success")
                        {
                            Swal.fire({
                                icon: 'success',
                                title: 'تم الاشتراك بنجاح',
                                text: 'شكراً لاشتراكك.',
                                confirmButtonText: 'موافق'
                            });
                        } else if (response === "Exist")
                        {
                            Swal.fire({
                                icon: 'info',
                                title: 'البريد موجود بالفعل',
                                text: 'هذا البريد الإلكتروني مشترك بالفعل.',
                                confirmButtonText: 'موافق'
                            });
                        } else if (response === "Failed")
                        {
                            Swal.fire({
                                icon: 'error',
                                title: 'خطأ في الاشتراك',
                                text: 'حدث خطأ أثناء الاشتراك، حاول مرة أخرى.',
                                confirmButtonText: 'موافق'
                            });
                        } else if (response === "InvalidData")
                        {
                            Swal.fire({
                                icon: 'error',
                                title: 'بيانات غير صالحة',
                                text: 'يرجى إدخال بيانات صالحة.',
                                confirmButtonText: 'موافق'
                            });
                        }
                    } else
                    {
                        // English messages
                        if (response === "Success")
                        {
                            Swal.fire({
                                icon: 'success',
                                title: 'Subscribed Successfully',
                                text: 'Thank you for subscribing.',
                                confirmButtonText: 'OK'
                            });
                        } else if (response === "Exist")
                        {
                            Swal.fire({
                                icon: 'info',
                                title: 'Email Already Exists',
                                text: 'This email is already subscribed.',
                                confirmButtonText: 'OK'
                            });
                        } else if (response === "Failed")
                        {
                            Swal.fire({
                                icon: 'error',
                                title: 'Subscription Failed',
                                text: 'An error occurred during the subscription, please try again.',
                                confirmButtonText: 'OK'
                            });
                        } else if (response === "InvalidData")
                        {
                            Swal.fire({
                                icon: 'error',
                                title: 'Invalid Data',
                                text: 'Please enter valid data.',
                                confirmButtonText: 'OK'
                            });
                        }
                    }
                },
                error: function ()
                {
                    if (currentLanguage === 'ar')
                    {
                        Swal.fire({
                            icon: 'error',
                            title: 'خطأ',
                            text: 'حدث خطأ غير متوقع.',
                            confirmButtonText: 'موافق'
                        });
                    } else
                    {
                        Swal.fire({
                            icon: 'error',
                            title: 'Error',
                            text: 'An unexpected error occurred.',
                            confirmButtonText: 'OK'
                        });
                    }
                }
            });
        });







        $('#submitReview').on('submit', function (e)
        {
            e.preventDefault(); // Prevent page refresh
            var formData = $(this).serialize();

            $.ajax({
                url: `/Products/SubmitReview?language=${currentLanguage}`,
                type: 'POST',
                data: formData,
                success: function (response)
                {
                    if (currentLanguage === 'ar')
                    {
                        // Arabic messages
                        if (response === "Success")
                        {
                            Swal.fire({
                                icon: 'success',
                                title: 'تم إرسال التقييم بنجاح',
                                text: 'شكراً لمراجعتك.',
                                confirmButtonText: 'موافق'
                            });
                        }
                        else if (response === "Failed")
                        {
                            Swal.fire({
                                icon: 'error',
                                title: 'خطأ في إرسال المراجعة',
                                text: 'حدث خطأ أثناء إرسال المراجعة، حاول مرة أخرى.',
                                confirmButtonText: 'موافق'
                            });
                        }
                        else if (response === "InvalidData")
                        {
                            Swal.fire({
                                icon: 'error',
                                title: 'بيانات غير صالحة',
                                text: 'يرجى إدخال بيانات صالحة.',
                                confirmButtonText: 'موافق'
                            });
                        }
                    } else
                    {
                        if (response === "Success")
                        {
                            Swal.fire({
                                icon: 'success',
                                title: 'Review submitted successfully',
                                text: 'Thank you for your review.',
                                confirmButtonText: 'OK'
                            });
                        }
                        else if (response === "Failed")
                        {
                            Swal.fire({
                                icon: 'error',
                                title: 'Error submitting review',
                                text: 'There was an error submitting your review, please try again.',
                                confirmButtonText: 'OK'
                            });
                        } else if (response === "InvalidData")
                        {
                            Swal.fire({
                                icon: 'error',
                                title: 'Invalid Data',
                                text: 'Please enter valid data.',
                                confirmButtonText: 'OK'
                            });
                        }
                    }
                },
                error: function ()
                {
                    if (currentLanguage === 'ar')
                    {
                        Swal.fire({
                            icon: 'error',
                            title: 'خطأ',
                            text: 'حدث خطأ غير متوقع.',
                            confirmButtonText: 'موافق'
                        });
                    } else
                    {
                        Swal.fire({
                            icon: 'error',
                            title: 'Error',
                            text: 'An unexpected error occurred.',
                            confirmButtonText: 'OK'
                        });
                    }
                }
            });
        });


    });
}