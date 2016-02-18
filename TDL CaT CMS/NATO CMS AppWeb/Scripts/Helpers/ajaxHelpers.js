"use strict";
var ajaxHelpers = {
    //Helper methods for working with AJAX requests.

    addHeaderToAjaxPosts: function (key, value) {
        ///<summary>Adds a header to all AJAX POST requests.</summary>
        ///<param name="key" type="string">The name of the header (must being with "X-").</param>
        ///<param name="value" type="string">The value of the header.</param>

        if (!ajaxHelpers.validateHeaderPrefixKey(key)) {
            throw "Header key '" + key + "' does not being with 'X-'.";
        }

        $.ajaxPrefilter(function (options, originalOptions, jqXhr) {
            if (options.type.toUpperCase() === "POST") {
                jqXhr.setRequestHeader(key, value);
            }
        });
    },

    validateHeaderPrefixKey: function(key) {
        ///<summary>Checks if a X header key name is valid.</summary>
        ///<param name="key" type="string">The name of the header.</param>
        ///<returns type="Boolean">True if key name is valid, false otherwise.</returns>

        var X_HEADER_PREFIX = "X-";
        var isValid = false;

        if (key.substring(0, 2) === X_HEADER_PREFIX) {
            isValid = true;
        }

        return isValid;
    }
};
