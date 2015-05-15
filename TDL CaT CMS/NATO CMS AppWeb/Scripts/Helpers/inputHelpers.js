"use strict";
var inputHelpers = {
    //Helpers for working with Bootstrap HTML input groups with jQuery and jQuery Validate.

    showAndRequireInput: function (input) {
        /// <summary>Shows the passed input and makes it a required field.</summary>
        /// <param name="input" type="Object">jQuery object of the input field which is in the form group to show.</param>

        inputHelpers.showInput(input, true);
    },

    showInput: function (input, required) {
        /// <summary>Shows the passed input and optionally makes it a required field.</summary>
        /// <param name="input" type="Object">jQuery object of the input field which is in the form group to show.</param>
        /// <param name="required" type="Boolean">Whether or not to make the field required.</param>

        inputHelpers.changeFormGroupVisibility(input, true);
        inputHelpers.changeInputRequired(input, required);
    },

    hideInput: function(input) {
        /// <summary>Resets input field.</summary>
        /// <param name="input" type="Object">jQuery object containing input to reset and hide.</param>

        inputHelpers.changeFormGroupVisibility(input, false);
        inputHelpers.changeInputRequired(input, false);
        inputHelpers.clearInput(input);
    },

    hideInputs: function (inputsToHide) {
        /// <summary>Resets input fields.</summary>
        /// <param name="inputsToHide" type="Array">Array of jQuery objects containing inputs to reset and hide.</param>

        jQuery.each(inputsToHide, function (index, input) {
            inputHelpers.hideInput(input);
        });
    },

    changeInputRequired: function (input, required) {
        /// <summary>Sets whether the passed input is required or not.</summary>
        /// <param name="input" type="Object">jQuery object of the input field which needs to be required or not.</param>
        /// <param name="required" type="Boolean">True to require the input, false otherwise.</param>

        if (required) {
            input.rules("add", "required");
        }
        else {
            input.rules("remove", "required");
        }
    },

    changeFormGroupVisibility: function (input, show) {
        /// <summary>Hides or shows a form group by adding/removing the hide class to the passed inputs closest form-group classed element.</summary>
        /// <param name="input" type="Object">jQuery object of the input field which is in the form group to show or hide.</param>
        /// <param name="show" type="Boolean">True to show the form group, false to hide it.</param>

        var formGroup = input.closest(".form-group");

        if (show) {
            formGroup.removeClass("hide");
        }
        else {
            formGroup.addClass("hide");
        }
    },

    clearInput: function (input) {
        /// <summary>Sets the value of the passed input to be empty.</summary>
        /// <param name="input" type="Object">jQuery object of the input field to clear.</param>

        input.val("");
    },

    getValueAsInt: function (field) {
        /// <summary>Gets the value of the passed input as an integer.</summary>
        /// <param name="field" type="Object">jQuery object of the input field containing the value.</param>
        /// <returns type="Number">Value of the field as an integer.</returns>

        return parseInt(field.val());
    },

    getCheckboxAsBool: function(field) {
        /// <summary>Gets the value of the passed check box as a boolean.</summary>
        /// <param name="field" type="Object">jQuery object of the check box field.</param>
        /// <returns type="Number">Value of the field as a boolean.</returns>

        return field.prop("checked");
    }
};