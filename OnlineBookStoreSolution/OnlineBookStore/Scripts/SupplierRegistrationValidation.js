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
            txtSupplierName:
                {
                    required: true,
                    maxlength: 20,
                    minlength: 2
                },

            txtSupplierEmail:
                {
                    required: true,
                    email: true,
                    maxlength: 30,
                    minlength: 2
                },
            txtSupplierPhoneNumber:
                {
                    required: true
                },

            txtSupplierPassword:
                {
                    required: true
                },
            txtSupplierReenterPassword:
                {
                    required: true,
                },

            txtSupplierAddress:
                {
                    required: true,
                    maxlength: 10,
                    minlength: 5
                },            
        },

        errorclass: "invalid",

        messages:
        {

            txtSupplierName:
                {
                    required: "Please enter title name",
                    email:"Enter an email type",
                    minlength: "Please enter longer name",
                    maxlength: "Please enter shorter name"
                },

            txtSupplierEmail:
                {
                    required: "Please enter author name",
                    minlength: "Please enter longer name",
                    maxlength: "Please enter shorter name"
                },
            txtaBookDescription:
                {
                    required: "Please enter description",
                    minlength: "Please enter longer description",
                    maxlength: "Please enter shorter description"
                },

            txtBookPrice:
                {
                    required: "Please enter price",
                },
            txtBookStock:
                {
                    required: "Please enter stock",
                },

            txtBookISBN:
                {
                    required: "Please enter ISBN",
                    minlength: "Please enter longer ISBN",
                    maxlength: "Please enter shorter ISBN"
                },
            fuBookImage:
                {
                    required: "Please enter image ",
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
