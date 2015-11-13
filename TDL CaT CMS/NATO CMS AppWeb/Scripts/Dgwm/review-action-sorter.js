"use strict";
//Ajax call to the IncreaseActionLine method, increases the order of
    //The action line
    function IncreaseActionLine(id,postUrl) {

        if (id) {
            var serialisedForm = $("#editReviewLinesForm").serialize() + '&' + 'reviewLineId=' + id;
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
//Action line
function DecreaseActionLine(id, postUrl) {
    if (id) {
        var serialisedForm = $("#editReviewLinesForm").serialize() + '&'+'reviewLineId='+id;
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
