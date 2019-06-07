$.validator.addMethod("endofcommentorsilence", function (value, element, params) {

    if (params.required) {
        if (Date.parse(convertToJsDateString($(element).val())) < Date.parse(convertToJsDateString(params.date))) {
            return false;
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

function convertToJsDateString(dateString) {
    ///<summary>Converts a date string in the format dd/MM/yyyy to a date string that can be parsed in javascript.</summary>
    ///<param name="dateString" type="string">The date string.</param>

    var returnValue = '1970-01-10T00:00:00.000+00:00';

    var datePattern = /(3[01]|[12][0-9]|0[1-9])\/(1[0-2]|0[1-9])\/[0-9]{4}/;
    var passesRegEx = datePattern.test(dateString);

    if (passesRegEx) {
        var dateParts = dateString.split('/');
        var testDateString = dateParts[2] + '-' + dateParts[1] + '-' + dateParts[0] + 'T00:00:00.000+00:00';
        var testDate = new Date(testDateString);
        if (!isNaN(testDate)) {
            returnValue = testDateString;
        }
    }

    return returnValue;
}