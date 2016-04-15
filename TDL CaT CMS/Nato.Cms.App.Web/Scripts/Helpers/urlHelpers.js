"use strict";
var urlHelpers = {
    // Helpers for working with URLs.

    getUrlHashValueForKey: function(key) {
        /// <summary>Gets the specified key from a URL hash.</summary>
        /// <returns type="String">Hash value for the passed key.</returns>

        var hashKeyValues = urlHelpers.parseParms(urlHelpers.getUrlHashValue());
        return hashKeyValues[key];
    },

    getUrlHashValue: function() {
        /// <summary>Splits a query string into an JavaScript object.</summary>
        /// <returns type="String">Hash value from the URL with the # removed.</returns>

        return window.location.hash.substring(1);
    },

    parseParms: function (str) {
        /// <summary>Splits a query string into an JavaScript object.</summary>
        /// <param name="str">The query string to process.</param>
        /// <returns type="Object">Object containing key values pairs.</returns>
        /// Taken from: http://stackoverflow.com/questions/23481979/function-to-convert-url-hash-parameters-into-object-key-value-pairs

        var pieces = str.split("&"), data = {}, i, parts;
        for (i = 0; i < pieces.length; i++) {
            parts = pieces[i].split("=");
            if (parts.length < 2) {
                parts.push("");
            }
            data[decodeURIComponent(parts[0])] = decodeURIComponent(parts[1]);
        }
        return data;
    }
}
