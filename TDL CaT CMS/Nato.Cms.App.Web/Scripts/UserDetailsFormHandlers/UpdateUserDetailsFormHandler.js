'use strict';
var CoreUserDetailsFormHandler, inputHelpers, Enum;

// =======================================
// CONSTRUCTOR
// =======================================
function UpdateUserDetailsFormHandler(inputFields) {
    /// <summary>Constructor for UpdateUserDetailsEditor.</summary>
    /// <param name="inputFields" type="Object">Object containing the inputs of the form.</param>
    /// <remarks>Constructor passes fields to the base constructor.</remarks>

    CoreUserDetailsFormHandler.call(this, inputFields);
}

// RequestAccessDetailsEditor "extends" CoreDetailsEditor.
UpdateUserDetailsFormHandler.prototype = Object.create(CoreUserDetailsFormHandler.prototype);

// =======================================
// EDITOR INITIALISATION
// =======================================
UpdateUserDetailsFormHandler.prototype.initialiseEditor = function () {
    /// <summary>Initialises initial values and adds event handlers.</summary>

    // Initialise base logic.
    CoreUserDetailsFormHandler.prototype.initialiseEditor.call(this);

    // Initialise request access logic.
    this.storeDropDownInitialState();
}

UpdateUserDetailsFormHandler.prototype.validateInputFields = function () {
    /// <summary>Validates that the input fields passed to this class contains all required inputs.</summary>

    // Validate base inputs.
    CoreUserDetailsFormHandler.prototype.validateInputFields.call(this);

    // Validate update user inputs.
    var expectedInputs = [
        'delegation',
        'natoOrganisation',
        'officeSymbol'
    ];
    jQuery.each(expectedInputs, $.proxy(CoreUserDetailsFormHandler.validateInput, this));
}

UpdateUserDetailsFormHandler.prototype.storeDropDownInitialState = function () {
    /// <summary>Stores the current HTML of drop down inputs into variables.</summary>

    this.initialDelegations = this.inputFields.delegation.html();
    this.initialNationalities = this.inputFields.nationality.html();
    this.initialOfficeSymbols = this.inputFields.officeSymbol.html();
}

UpdateUserDetailsFormHandler.prototype.showInputsWithValues = function () {
    /// <summary>Shows hidden status inputs that have data in them. For use on page load (e.g. when server returns form with model errors).</summary>

    // Check base inputs.
    CoreUserDetailsFormHandler.prototype.showInputsWithValues.call(this);

    // Check update user specific inputs.
    var inputsToCheck = [
        this.inputFields.natoOrganisation,
        this.inputFields.officeSymbol
    ];
    jQuery.each(inputsToCheck, $.proxy(CoreUserDetailsFormHandler.showNonBlankInput, this));
}

UpdateUserDetailsFormHandler.prototype.bindEventHandlers = function() {
    /// <summary>Attaches event handlers to DOM objects that need them.</summary>

    // Bind handlers for base inputs.
    CoreUserDetailsFormHandler.prototype.bindEventHandlers.call(this);

    // Bind request access specific inputs.
    //this.inputFields.nationality.change($.proxy(this.onGroupNationalityChange, this));
    this.inputFields.delegation.change($.proxy(this.onDelegationChange, this));
}

UpdateUserDetailsFormHandler.prototype.updateNationalityDropdown = function (selectedStatus) {
    /// <summary>Restores the initial state of the Nationality input and then removes nations depending on selected Status.</summary>
    /// <param name="selectedStatus" type="Number">The Status enum value that is currently selected.</param>

    this.inputFields.nationality.html(this.initialNationalities);

    if (selectedStatus === Enum.Statuses.NATO) {
        this.inputFields.nationality
            .children('option')
            .not('option[value=""]') // To keep blank first option.
            .not('option[data-natomember="True"]') // To keep NATO nations only.
            .remove();
    }
}

UpdateUserDetailsFormHandler.prototype.updateOfficeSymbolDropdown = function (selectedOrganisationId) {
    /// <summary>Restores the initial state of the Office Symbol input and then removes symbols depending on selected organisation.</summary>
    /// <param name="selectedOrganisationId" type="Number">The ID of the selected NATO organisation.</param>

    this.inputFields.officeSymbol.html(this.initialOfficeSymbols);

    this.inputFields.officeSymbol
        .children('option')
        .not('option[value=""]') // To keep blank first option.
        .not(function () {
            // To keep options associated with the selected organisation.
            var natoOrganisationIds = [];
            var natoOrganisationsData = $(this).data('nato-organisations');
            if (natoOrganisationsData) {
                natoOrganisationIds = String(natoOrganisationsData).split(';');
            }

            return $.inArray(selectedOrganisationId.toString(), natoOrganisationIds) !== -1;
        })
        .remove();

    // Check if only option is the placeholder, if it is hide the input.
    if (this.inputFields.officeSymbol.children('option').length <= 1) {
        inputHelpers.hideInput(this.inputFields.officeSymbol);
    }
}

// =======================================
// EVENT HANDLERS
// =======================================

UpdateUserDetailsFormHandler.prototype.onDelegationChange = function () {
    /// <summary>Event handler for when the Delegation field is changed.</summary>

    var selectedDelegation = inputHelpers.getValueAsInt(this.inputFields.delegation);

    if (isNaN(selectedDelegation)) {
        inputHelpers.showAndRequireInput(this.inputFields.delegation);
    }
}

// =======================================
// HELPER FUNCTIONS
// =======================================

UpdateUserDetailsFormHandler.prototype.repopulateSelectList = function (selectList, values) {
    /// <summary>Remove and replace all elements within an input select list.</summary>
    /// <param name="selectList" type="Object">The jQuery select list object to refresh.</param>
    /// <param name="values" type="Object">The values to replace the select list with. All values must have a property named 'Value' and 'Text'.</param>

    selectList.append($('<option/>'));
    $.each(values, function (key, value) {
        RequestAccessDetailsFormHandler.appendSelectListItem(selectList, value.Value, value.Text);
    });
}

UpdateUserDetailsFormHandler.appendSelectListItem = function (selectList, value, itemName) {
    /// <summary>Append a option to an input select list, if one does not exist already.</summary>
    /// <param name="selectList" type="Object">The jQuery select list object to append item to.</param>
    /// <param name="value" type="String">The value of the appended select list item.</param>
    /// <param name="itemName" type="String">The text that will be shown for the appended item.</param>

    var groupManagerValue = selectList.find('option[value="' + value + '"]').length > 0;

    if (groupManagerValue === false) {
        selectList.append($('<option>', {
            value: value,
            text: itemName
        }));
    }
}
