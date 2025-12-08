"use strict";
var nominateHodRequestHelper = {
    //Helper methods for working with AJAX requests etc.

    initialiseForm: function (hodAccountIds) {

        this.hodAccounts = [];
        $('button[id="submitRequestBtn"]').addClass("disabled");
        $('.toast').hide();
        $('.toast').on("click", nominateHodRequestHelper.closeToast);
        $.each(hodAccountIds, function (key, value) {
            var hodAccount = {
                id: value,
                isProcessed: false,
                hasFocus: false
            };
            nominateHodRequestHelper.hodAccounts.push(hodAccount);
            $('#' + value + "-button").addClass("disabled");
            $('#' + value + "-button").on("click", value, nominateHodRequest);
            $('#' + value + "-list").on("change", value, nominateHodRequestHelper.validateSelect);
        });
    },

    setupRequest: function (hodAccountId) {

        var hodAccount = this.hodAccounts.find(item => item.id === hodAccountId);
        hodAccount.hasFocus = true;
        this.payload.currentHodAccountId = hodAccount.id;
        this.payload.nomineeAccountId = parseInt($('#' + hodAccountId + "-list").val());
    },

    validateSelect: function (event) {

        if (event.target.value != '') {
            $('#' + event.data + '-button').removeClass('disabled');
        } else {
            $('#' + event.data + '-button').addClass('disabled');
        }
    },

    payload:{

        currentHodAccountId: null,
        nomineeAccountId: null
    },

    hodAccounts: [],

    closeToast: function () {

        $(this).fadeOut(500);
    },

    animateToast: function (selector) {
        $(selector).fadeIn(300);
        // $(selector).delay(5000).fadeOut(300);
        setTimeout(function () {
            $(selector).fadeOut(300);
        }, 5000);
    },

    onAjaxSuccess: function (data) {

        if (data.Success) {
            $('#nominate-toast-result').text('Success');
            $('#nominate-toast-message').text('Head of Delegation added.');
        } else {
            $('#nominate-toast-result').text('Error');
            $('#nominate-toast-message').text('No further information available.');
            if (data.ErrorMessage != null) {
                $('#nominate-toast-message').text(data.ErrorMessage);
            }
        }
        this.animateToast('#nominate-toast');
        var hodAccount = this.hodAccounts.find(item => item.hasFocus === true);
        hodAccount.hasFocus = false;
        hodAccount.isProcessed = true;
        if (this.hodAccounts.find(item => item.isProcessed !== true) == null) {
            $('button[id="submitRequestBtn"]').removeClass("disabled");
        }
    },
    onAjaxError: function (data) {

        $('#nominate-toast-result').text('Error');
        $('#nominate-toast-message').text('No further information available.');
        if (data.status != null) {
            $('#nominate-toast-message').text("HTTP status code " + data.status);
        }
        this.animateToast('#nominate-toast');
        var hodAccount = this.hodAccounts.find(item => item.hasFocus === true);
        hodAccount.hasFocus = false;
        hodAccount.isProcessed = false;
    }
};

