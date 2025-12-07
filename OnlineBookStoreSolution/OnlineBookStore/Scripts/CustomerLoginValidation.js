/// <reference path="jquery-3.6.0.min.js" />

$(document).ready(function () {
    $("#form1").validate(
    {
        focusInvalid: false,
        focusCleanup: false,
        debug: false,
        onkeyup: false,
        onclick: false,
        onsubmit: false,
        maxlength: true,
        minLength: true,

        rules:
        {
            txtCustomerEmail:
                {
                    required: true,
                    maxlength: 20,
                    minlength: 2,
                    email : true
                },

            txtCustomerPassword:
                {
                    required: true,
                    maxlength: 255,
                    minlength: 5
                },
        },

        errorclass: "invalid",

        messages:
        {
            txtCustomerEmail: {
                required: "Please enter email",
                minlength: "Please enter longer email",
                maxlength: "Please enter shorter email",
                email: "Please enter a valid email",
            },
            txtCustomerPassword: {
                required: "Please enter password",
                minlength: "Please enter longer password",
                maxlength: "Please enter shorter password"
            }
        }
    });
    $("#btnLogin").click(function (e) {
        e.preventDefault();
        if ($("#form1").valid()) {
            $("#form1").submit();
        }
    });
});

