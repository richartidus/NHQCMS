$.validator.addMethod("endofcommentorsilence", function (value, element, params) {

    if (params.required) {
        if (Date.parse(convertToJsDateString($(element).val())) < Date.parse(convertToJsDateString(params.date))) {
            return false;
        }
    }
    return true;
});

$.validator.addMethod("endofcommentorsilencetime", function (value, element, params) {

    var endOfCommentOrSilence = $('#EndOfCommentOrSilence').val()

    if (params.required && endOfCommentOrSilence != undefined) {
        if (Date.parse(convertToJsDateString(endOfCommentOrSilence)) == Date.parse(convertToJsDateString(params.date))) {
            if (convertTimeStringToMinutes($(element).val()) < convertTimeStringToMinutes(params.time)) {
                return false;
            }
        }
    }
    return true;
});

$.validator.unobtrusive.adapters.add("endofcommentorsilence", ["required", "date"],
    function (options) {
        options.rules['endofcommentorsilence'] = {
            required: options.params.required,
            date: options.params.date
        };
        options.messages['endofcommentorsilence'] = options.message;
    }
);

$.validator.unobtrusive.adapters.add("endofcommentorsilencetime", ["required", "date", "time"],
    function (options) {
        options.rules['endofcommentorsilencetime'] = {
            required: options.params.required,
            date: options.params.date,
            time: options.params.time
        };
        options.messages['endofcommentorsilencetime'] = options.message;
    }
);

function convertToJsDateString(dateString) {
    ///<summary>Converts a date string in the format dd/MM/yyyy to a date string that can be parsed in javascript.</summary>
    ///<param name="dateString" type="string">The date string.</param>
    ///<returns>A valid date string.</returns>

    var returnValue = '1970-01-10T00:00:00.000+00:00';

    var datePattern = /(3[01]|[12][0-9]|0[1-9])\/(1[0-2]|0[1-9])\/[0-9]{4}/;

    if (datePattern.test(dateString)) {
        var dateParts = dateString.split('/');
        var testDateString = dateParts[2] + '-' + dateParts[1] + '-' + dateParts[0] + 'T00:00:00.000+00:00';
        var testDate = new Date(testDateString);
        if (!isNaN(testDate)) {
            returnValue = testDateString;
        }
    }

    return returnValue;
}

function convertTimeStringToMinutes(timeStr) {
    ///<summary>Converts a time string in the format hh:mm to an integer repesenting the time in minutes.</summary>
    ///<param name="timeStr" type="string">The time string.</param>
    ///<returns>A valid date string.</returns>

    var returnValue = 0;

    var timePattern = /((0[0-9]|1[0-9]|2[0-3]):[0-5][0-9])/;

    if (timePattern.test(timeStr)) {
        var timeParts = timeStr.split(':');
        returnValue = (parseInt(timeParts[0]) * 60) + parseInt(timeParts[1]);
    }

    return returnValue;
}