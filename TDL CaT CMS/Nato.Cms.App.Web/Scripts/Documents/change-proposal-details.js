'use strict';
var inputHelpers;

function changeProposalDetails(propertyIds) {
    /// <summary>Responsible for the hiding and showing of elements when modifing change Proposal details.</summary>
    /// <param name="propertyIds" type="Object">The Ids of elements that are interacted with.</param>

    /// <field name="properties" type="Object">The Ids of properties used within the form.</field>
    var properties = propertyIds;

    /// <field name="self" type="Object">A reference to the current object.</field>
    var self = $(this);

    self.onCirChange = function () {
        /// <summary>Updates required fields depending on CIR state.</summary>

        var cirSelected = inputHelpers.getCheckboxAsBool(properties.cirInput);

        if (cirSelected) {
            inputHelpers.showAndRequireInput(properties.nedInput);
        } else {
            inputHelpers.hideInput(properties.nedInput);
        }
    };

    self.onConfigurationItemChange = function () {
        /// <summary>Event handler for when the Configuration Item value is changed.</summary>

        if (properties.configurationItemInput.val() === "") {
            inputHelpers.clearDropdown(properties.configurationItemEditionInput);

            inputHelpers.changeInputRequired(properties.configurationItemEditionInput, false);
            inputHelpers.setDisabledAttribute(properties.configurationItemEditionInput, true);
        } else {
            loadConfigurationItemEditions();
        }

    };

    assignEventHandlers();

    function loadConfigurationItemEditions() {
        /// <summary>Runs an AJAX request to get configuration item editions for the selected configuration item.</summary>

        inputHelpers.setDropDownLoading(properties.configurationItemEditionInput);

        $.ajax(properties.configurationItemEditionUrl,
            {
                data: JSON.stringify({ configurationItemId: $(properties.configurationItemInput).val() }),
                contentType: "application/json",
                method: "POST"
            })
            .done(function (response) {
                if (response.Success === true) {
                    updateConfigurationItemEditions(response.Values);
                } else {
                    alert(response.ErrorMessage);
                }
            });
    }

    function updateConfigurationItemEditions(values) {
        /// <summary>Iterates the passed values and adds them to the Configuration Item Editions drop-down.</summary>
        /// <param name="values" type="object">The values to add to the drop-down.</param>

        inputHelpers.setDisabledAttribute(properties.configurationItemEditionInput, false);
        inputHelpers.clearDropdown(properties.configurationItemEditionInput);

        if (values.length === 0) {
            inputHelpers.setDisabledAttribute(properties.configurationItemEditionInput, true);
        } else {
            $.each(values, function (index, value) {
                $(properties.configurationItemEditionInput).append(inputHelpers.createOption(value.Id, value.Name));
            });
        }
    }

    function assignEventHandlers() {
        /// <summary>Attaches event handlers to DOM objects that need them.</summary>

        $(properties.cirInput).change(self.onCirChange);
        $(properties.configurationItemInput).change(self.onConfigurationItemChange);
    }

    return self;
}