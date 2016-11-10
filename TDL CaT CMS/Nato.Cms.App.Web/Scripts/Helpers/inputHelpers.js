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

    hideInput: function (input) {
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
            input.trigger('show');
        }
        else {
            formGroup.addClass("hide");
            input.trigger('hide');
        }
    },

    clearInput: function (input) {
        /// <summary>Sets the value of the passed input to be empty.</summary>
        /// <param name="input" type="Object">jQuery object of the input field to clear.</param>

        input.val("");
    },

    enableInput: function (input) {
        /// <summary>Enables an input.</summary>
        /// <param name="input" type="Object">jQuery object of the input field to enable.</param>

        input.removeAttr('disabled');
    },

    disableInput: function (input) {
        /// <summary>Disables an input.</summary>
        /// <param name="input" type="Object">jQuery object of the input field to disable.</param>

        input.attr('disabled', 'disabled');
    },

    validateInput: function (input) {
        /// <summary>Executes validation on a single input.</summary>
        /// <param name="input" type="Object">jQuery object of the input to validate.</param>
        /// <returns type="Boolean">True if valid, false otherwise.</returns>

        var validator = inputHelpers.getInputForm(input).validate();
        return validator.element(input);
    },

    getInputForm: function (input) {
        /// <summary>Gets the nearest form element above an input.</summary>
        /// <param name="input" type="Object">jQuery object of the input to get the form of.</param>
        /// <returns type="Object">Closest form element to the input.</returns>

        return input.closest("form");
    },

    getValueAsInt: function (field) {
        /// <summary>Gets the value of the passed input as an integer.</summary>
        /// <param name="field" type="Object">jQuery object of the input field containing the value.</param>
        /// <returns type="Number">Value of the field as an integer.</returns>

        return parseInt(field.val());
    },

    getCheckboxAsBool: function (field) {
        /// <summary>Gets the value of the passed check box as a boolean.</summary>
        /// <param name="field" type="Object">jQuery object of the check box field.</param>
        /// <returns type="Number">Value of the field as a boolean.</returns>

        return field.prop("checked");
    },

    setButtonProcessingState: function (button, isProcessing) {
        /// <summary>Changes a button element to show a processing message and spinner.</summary>
        /// <param name="button" type="object">jQuery object of the button to change.</param>
        /// <param name="isProcessing" type="boolean">Indicates whether the button is processing.</param>

        if (isProcessing) {
            button.attr("disabled", "disabled").html('<i class="fa fa-spinner fa-spin"></i> Processing...');
        } else {
            var textValue = button.data("initial");
            button.removeAttr("disabled", "disabled").html(textValue);
        }
    },

    setElementProcessing: function (element, isProcessing) {
        /// <summary>Changes the content of an element to show a processing message and spinner.</summary>
        /// <param name="element" type="Object">jQuery object of the element to have the processing text inserted into.</param>
        /// <param name="isProcessing" type="boolean">Indicates whether the element is processing.</param>

        if (isProcessing) {
            element.attr("disabled", "disabled").html('<i class="fa fa-spinner fa-spin"></i> Processing...');
        } else {
            element.removeAttr("disabled", "disabled").empty();
        }
    },

    setDropDownProcessingState: function(dropDown) {
        /// <summary>Replaces options in a select to show a processing message, and disabled the field.</summary>
        /// <param name="dropDown" type="Object">jQuery object of the drop-down to change.</param>

        // Set contents of drop-down to only show Processing.
        var processingOption = $('<option/>').text('Processing...');
        dropDown.html(processingOption);

        // Disable the drop-down.
        inputHelpers.disableInput(dropDown);
    },

    formIsValid: function(form) {
        /// <summary>Checks with jQuery validate to see if the passed form is valid.</summary>
        /// <param name="form" type="object">jQuery object of the form to validate.</param>

        form.validate();
        return form.valid();
    },

    disableForm: function (form) {
        /// <summary>Sets all input elements in a form to read-only.</summary>
        /// <param name="form" type="object">jQuery object of the form to disable.</param>

        form.find(":input").attr("readonly", "readonly");
        form.find(":input").attr("disabled", "disabled");
        form.find("select").attr("disabled", "disabled");
    },

    enableForm: function (form) {
        /// <summary>Sets all input elements in a form to remove read-only.</summary>
        /// <param name="form" type="object">jQuery object of the form to enable.</param>

        form.find(":input").removeAttr("readonly");
        form.find(":input").removeAttr("disabled");
        form.find("select").removeAttr("disabled");
        form.find("select").removeAttr("readonly");
    },

    intValueIsInArray: function (element, array) {
        /// <summary>Checks to see if the integer value of an input element is present in an array of integers.</summary>
        /// <param name="element" type="object">jQuery object of the element to get the integer value from.</param>
        /// <param name="array" type="Array">Array of integer values to look for.</param>
        /// <returns type="boolean">True if the integer value of the element is in the array, false otherwise.</returns>

        var VALUE_NOT_FOUND = -1;
        return jQuery.inArray(inputHelpers.getValueAsInt(element), array) !== VALUE_NOT_FOUND;
    },

    applyReadonlyElement: function (element) {
        /// <summary>Makes an input element readonly.</summary>
        /// <param name="element" type="object">jQuery object of the element to make readonly.</param>

        element.attr('readonly', 'readonly');
    },

    removeReadonlyElement: function (element) {
        /// <summary>Removes an input element's readonly attribute.</summary>
        /// <param name="element" type="object">jQuery object of the element to remove the readonly attribute from.</param>

        element.removeAttr('readonly');
    },

    applyReadonlySelectList: function (dropDownListElement) {
        /// <summary> Makes a drop down list element readonly.</summary>
        /// <param name="dropDownListElement" type="object">jQuery drop down list object to make readonly.</param>

        inputHelpers.applyReadonlyElement(dropDownListElement);
        dropDownListElement.find(':not(:selected)').attr('disabled', true);
        dropDownListElement.find(':not(:selected)').attr('readonly', 'readonly');
    },

    removeReadonlySelectList: function (dropDownListElement) {
        /// <summary> Removes a drop down list element's readonly attribute..</summary>
        /// <param name="dropDownListElement" type="object">jQuery drop down list object to remove readonly attribute from..</param>

        inputHelpers.removeReadonlyElement(dropDownListElement);
        dropDownListElement.find(':not(:selected)').attr('disabled', false);
        dropDownListElement.find(':not(:selected)').removeAttr('readonly');
    },

    clearDropdown: function (selectInput) {
        /// <summary>Clears the passed drop-down input and adds a blank option to it.</summary>
        /// <param name="selectInput" type="Object">The select element to change.</param>

        $(selectInput)
            .empty()
            .append(inputHelpers.getEmptyOption())
    },

    getEmptyOption: function () {
        /// <summary>Creates an empty option element.</summary>
        /// <returns type="Object">jQuery object containing the new empty option element.</returns>

        return $("<option/>");
    },

    getLoadingOption: function () {
        /// <summary>Creates an option element which displays 'Loading...'.</summary>
        /// <returns type="Object">jQuery object containing the option element.</returns>

        return inputHelpers.getEmptyOption().text("Loading...");
    },

    setDropDownLoading: function (selectInput) {
        /// <summary>Clears the passed drop-down input, adds a loading message and disables it.</summary>
        /// <param name="selectInput" type="Object">The select element to change.</param>

        $(selectInput)
            .empty()
            .append(inputHelpers.getLoadingOption)
            .attr("disabled", "disabled");
    },

    createOption: function (value, text) {
        /// <summary>Creates a option element for use in select elements.</summary>
        /// <param name="value" type="string">The form value to give the option.</param>
        /// <param name="text" type="string">The displayed text for the option.</param>
        /// <returns type="Object">jQuery object containing the new option element.</returns>

        var newOption = $("<option/>");
        newOption.val(value);
        newOption.text(text);

        return newOption;
    },

    setDisabledAttribute: function (input, disable) {
        /// <summary>Sets the disabled attribute on the passed input.</summary>
        /// <param name="input" type="Object">jQuery object of the input field to change the disabled status of.</param>
        /// <param name="disable" type="Boolean">True to disable the input, false to enable.</param>

        if (disable) {
            $(input).attr("disabled", "disabled");
        } else {
            $(input).removeAttr("disabled", "disabled");
        }
    }
};
