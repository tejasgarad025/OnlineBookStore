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
            txtBookTitle:
                {
                    required: true,
                    maxlength: 20,
                    minlength: 2
                },

            txtBookAuther:
                {
                    required: true,
                    maxlength: 20,
                    minlength: 2
                },
            txtaBookDescription:
                {
                    required: true
                },

            txtBookPrice:
                {
                    required: true
                },
            txtBookStock:
                {
                    required: true,
                },

            txtBookISBN:
                {
                    required: true,
                    maxlength: 10,
                    minlength: 5
                },
            fuBookImage:
                {
                    required: true,
                },
        },

        errorclass: "invalid",

        messages:
        {
           
            txtBookTitle:
                {
                    required: "Please enter title name",
                    minlength: "Please enter longer name",
                    maxlength: "Please enter shorter name"
                },

            txtBookAuther:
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
        if ($("#form1").valid()) {
            $("#form1").submit();
        }
        else {
            e.preventDefault();
        }
        
    });
});