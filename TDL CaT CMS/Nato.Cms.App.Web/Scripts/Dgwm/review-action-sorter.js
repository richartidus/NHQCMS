"use strict";
//Ajax call to the IncreaseActionLine method, increases the order of
    //The action line via its order number. Order Number is used because the id of a new line could be 0.
    function IncreaseActionLine(orderNumber,postUrl) {

        if (orderNumber) {
            var serialisedForm = $("#editReviewLinesForm").serialize() + '&' + 'orderNumber=' + orderNumber;
            $.ajax({
                type: "POST",
                url: postUrl,
                dataType: 'html',
                data: serialisedForm,
                success: function (response) {
                    $("#reviewLines").html(response);
                }
            });
        }
    };


//Ajax call to the DecreaseActionLine method, decreases the order of the
//The action line via its order number. Order Number is used because the id of a new line could be 0.
function DecreaseActionLine(orderNumber, postUrl) {
    if (orderNumber) {
        var serialisedForm = $("#editReviewLinesForm").serialize() + '&'+'orderNumber='+ orderNumber;
        $.ajax({
            type: "POST",
            url: postUrl,
            dataType: 'html',
            data: serialisedForm,
            success: function (response) {
                $("#reviewLines").html(response);
            },
        });
    }
};
