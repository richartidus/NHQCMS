"use strict";
var razorHelpers = {
    // Helpers for working with Razor syntax within JavaScript.

    outputWrapper: function(value) {
        /// <summary>Returns passed in value. When used with Razor output stops the editor showing Syntax Error.</summary>
        /// <param name="value" type="Object">Any JavaScript variable.</param>

        return value;
    }
}