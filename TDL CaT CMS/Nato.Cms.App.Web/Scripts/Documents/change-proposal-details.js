'use strict';
function changeProposalDetails(propertyIds) {
    /// <summary>Responsible for the hiding and showing of elements when modifing change Proposal details.</summary>
    /// <param name="propertyIds" type="Object">The Ids of elements that are interacted with.</param>

    /// The Ids of properties used within the form.
    var properties = propertyIds;

    assignEventHandlers();

    function onCirChange() {
        /// <summary>Updates required fields depending on CIR state.</summary>

        var cirSelected = inputHelpers.getCheckboxAsBool(properties.cirInput);

        if (cirSelected) {
            inputHelpers.showAndRequireInput(properties.nedInput);
        } else {
            inputHelpers.hideInput(properties.nedInput);
        }
    }

    function assignEventHandlers() {
        /// <summary>Attaches event handlers to DOM objects that need them.</summary>

        $(properties.cirInput).change(onCirChange);
    }
}