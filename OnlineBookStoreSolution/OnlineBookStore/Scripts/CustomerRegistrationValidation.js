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
            txtCustomerName:
                {
                    required: true,
                    maxlength: 20,
                    minlength: 2
                },

            txtCustomerEmail:
                {
                    required: true,
                    email: true,
                    maxlength: 30,
                    minlength: 5
                },
            txtCustomerPhoneNumber:
                {
                    required: true
                },

            txtCustomerPassword:
                {
                    required: true
                },
            txtCustomerReenterPassword:
                {
                    required: true,
                },

            txtCustomerAddress:
                {
                    required: true,
                    maxlength: 250,
                    minlength: 5
                },
        },

        errorclass: "invalid",

        messages:
        {

            txtCustomerName:
                {
                    required: "Please enter name",
                    minlength: "Please enter longer name",
                    maxlength: "Please enter shorter name"
                },

            txtCustomerEmail:
                {
                    required: "Please enter email",
                    email: "Enter a valid email",
                    minlength: "Please enter longer email",
                    maxlength: "Please enter shorter email"
                },            

            txtCustomerPhoneNumber:
                {
                    required: "Please enter phone number",
                },
            txtCustomerPassword:
                {
                    required: "Please enter password",
                },

            txtCustomerAddress:
                {
                    required: "Please enter address",
                    minlength: "Please enter longer address",
                    maxlength: "Please enter shorter address"
                },
            txtCustomerReenterPassword:
                {
                    required: "Please enter password again ",
                }
        }
    });
    $("#btnRegister").click(function (e) {
        e.preventDefault();
        if ($("#form1").valid()) {
            $("#form1").submit();
        }
    });
});