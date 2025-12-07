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
            txtCategoryName:
                {
                    required: true,
                    maxlength: 20,
                    minlength: 2
                },

            txtCategoryDescription:
                {
                    required: true,
                    maxlength: 255,
                    minlength: 5
                },
        },

        errorclass: "invalid", 

        messages:
        {
            txtCategoryName: {
                required: "Please enter category name",
                minlength: "Please enter longer name",
                maxlength: "Please enter shorter name"
            },
            txtCategoryDescription: {
                required: "Please enter description",
                minlength: "Please enter longer description",
                maxlength: "Please enter shorter description"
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
