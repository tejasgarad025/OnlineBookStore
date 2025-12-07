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
        max: true,
        min: true,

        rules:
        {
            txtBookQuantity:
                {
                    required: true,
                    max: 10,
                    min: 1,
                    digit: true
                },
        },

        errorclass: "invalid",

        messages:
        {
            txtBookQuantity: {
                required: "Please enter quantity",
                min: "Please enter more quantity",
                max: "Please enter less quantit (limit 10)",
                digit: "Enter Positive quantity"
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

