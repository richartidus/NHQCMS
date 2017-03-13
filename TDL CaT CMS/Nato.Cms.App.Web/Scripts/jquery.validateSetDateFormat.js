$(document).ready(function () {
    // Override jquery.validate's date formatting to be DD/MM/YYYY
    // Based on http://stackoverflow.com/a/21676149 but changed to use moment.js
    $.validator.methods.date = function (value, element) {
        return this.optional(element) || moment(value, 'DD/MM/YYYY', true).isValid();
    };
});