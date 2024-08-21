'use strict';
var CoreUserDetailsFormHandler, inputHelpers, Enum;

// =======================================
// CONSTRUCTOR
// =======================================
function RequestAccessDetailsFormHandler(inputFields) {
    /// <summary>Constructor for RequestAccessDetailsEditor.</summary>
    /// <param name="inputFields" type="Object">Object containing the inputs of the form.</param>
    /// <remarks>Constructor passes fields to the base constructor.</remarks>

    CoreUserDetailsFormHandler.call(this, inputFields);
}

// RequestAccessDetailsEditor "extends" CoreDetailsEditor.
RequestAccessDetailsFormHandler.prototype = Object.create(CoreUserDetailsFormHandler.prototype);

// =======================================
// EDITOR INITIALISATION
// =======================================
RequestAccessDetailsFormHandler.prototype.initialiseEditor = function () {
    /// <summary>Initialises initial values and adds event handlers.</summary>

    // Initialise base logic.
    CoreUserDetailsFormHandler.prototype.initialiseEditor.call(this);

    // Initialise request access logic.
    this.storeDropDownInitialState();
}

RequestAccessDetailsFormHandler.prototype.validateInputFields = function () {
    /// <summary>Validates that the input fields passed to this class contains all required inputs.</summary>

    // Validate base inputs.
    CoreUserDetailsFormHandler.prototype.validateInputFields.call(this);

    // Validate request access inputs.
    var expectedInputs = [
        'delegation',
        'nationality',
        'natoOrganisation',
        'officeSymbol',
        'associatedBody',
        'group',
        'userType',
        'multinationalOrganisation'
    ];
    jQuery.each(expectedInputs, $.proxy(CoreUserDetailsFormHandler.validateInput, this));
}

RequestAccessDetailsFormHandler.prototype.storeDropDownInitialState = function () {
    /// <summary>Stores the current HTML of drop down inputs into variables.</summary>

    this.initialNationalities = this.inputFields.nationality.html();
    this.initialOfficeSymbols = this.inputFields.officeSymbol.html();
}

RequestAccessDetailsFormHandler.prototype.showInputsWithValues = function () {
    /// <summary>Shows hidden status inputs that have data in them. For use on page load (e.g. when server returns form with model errors).</summary>

    // Check base inputs.
    CoreUserDetailsFormHandler.prototype.showInputsWithValues.call(this);

    // Check request access specific inputs.
    var inputsToCheck = [
        this.inputFields.natoOrganisation,
        this.inputFields.officeSymbol,
        this.inputFields.associatedBody,
        this.inputFields.group,
        this.inputFields.userType,
        this.inputFields.multinationalOrganisation
    ];
    jQuery.each(inputsToCheck, $.proxy(CoreUserDetailsFormHandler.showNonBlankInput, this));
}

RequestAccessDetailsFormHandler.prototype.bindEventHandlers = function() {
    /// <summary>Attaches event handlers to DOM objects that need them.</summary>

    // Bind handlers for base inputs.
    CoreUserDetailsFormHandler.prototype.bindEventHandlers.call(this);

    // Bind request access specific inputs.
    this.inputFields.group.change($.proxy(this.onGroupNationalityChange, this));
    this.inputFields.delegation.change($.proxy(this.onGroupDelegationChange, this));
    this.inputFields.natoOrganisation.change($.proxy(this.onNatoOrganisationChange, this));
    this.inputFields.associatedBody.change($.proxy(this.onAssociatedBodyChange, this));
    this.inputFields.associatedBody.on('hide', $.proxy(this.onAssociatedBodyHide, this));
}

RequestAccessDetailsFormHandler.prototype.updateNationalityDropdown = function (selectedStatus) {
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

RequestAccessDetailsFormHandler.prototype.updateOfficeSymbolDropdown = function (selectedOrganisationId) {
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
RequestAccessDetailsFormHandler.prototype.onStatusChange = function () {
    /// <summary>Event handler for when the Status field is changed. Updates/hides/shows other inputs depending on selection.</summary>

    // Handle base logic first.
    CoreUserDetailsFormHandler.prototype.onStatusChange.call(this);

    var selectedStatus = inputHelpers.getValueAsInt(this.inputFields.status);

    var inputsToHide = [
        this.inputFields.delegation,
        this.inputFields.natoOrganisation,
        this.inputFields.officeSymbol,
        this.inputFields.associatedBody,
        this.inputFields.group,
        this.inputFields.userType,
        this.inputFields.multinationalOrganisation
    ];
    inputHelpers.hideInputs(inputsToHide);

    var inputsToRequire = [];
    switch (selectedStatus) {
        case Enum.Statuses.National:
            inputsToRequire = [
                this.inputFields.delegation,
                this.inputFields.group
            ];
            break;
        case Enum.Statuses.NATO:
            inputsToRequire = [
                this.inputFields.natoOrganisation
            ];
            break;
        case Enum.Statuses.Industry:
            inputsToRequire = [
                this.inputFields.delegation,
                this.inputFields.group
            ];
            break;
        case Enum.Statuses.MultinationalOrganisation:
            inputsToRequire = [
                this.inputFields.group,
                this.inputFields.multinationalOrganisation
            ];
            break;
    }

    jQuery.each(inputsToRequire, function (index, input) {
        inputHelpers.showAndRequireInput(input);
    });

    this.updateNationalityDropdown(selectedStatus);
    this.updateGroupDropdown(selectedStatus);
}

RequestAccessDetailsFormHandler.prototype.updateGroupDropdown = function (selectedStatus) {
    /// <summary>Updates the group dropdown based on the selected status.</summary>
    /// <param name="selectedStatus" type="Number">The Status enum value that is currently selected.</param>

    if (selectedStatus !== Enum.Statuses.NATO) {
        this.inputFields.group
            .children('option')
            .not('option[value=""]') // To keep blank first option.
            .filter(function () {    // To remove the option 'NHQC3S'
                return $.trim($(this).text()) === 'NHQC3S'
            })
            .remove();
    }
}

RequestAccessDetailsFormHandler.prototype.onGroupNationalityChange = function () {
    /// <summary>Event handler for when the Group or Nationality fields are changed. Reloads User Types field from server.</summary>

    this.getValidUserTypes();
}
RequestAccessDetailsFormHandler.prototype.onGroupDelegationChange = function () {
    /// <summary>Event handler for when the Group or Delegation fields are changed. Reloads User Types field from server.</summary>

    this.getValidUserTypes();
}

RequestAccessDetailsFormHandler.prototype.onNatoOrganisationChange = function () {
    /// <summary>Event handler for when the NATO Organisation field is changed. Updates/hides/shows other inputs depending on selection.</summary>

    var selectedOrganisation = inputHelpers.getValueAsInt(this.inputFields.natoOrganisation);

    var inputsToHide = [];
    if (selectedOrganisation === Enum.NatoOrganisations.NHQC3S) {
        inputsToHide = [
            this.inputFields.group
        ];
        inputHelpers.showInput(this.inputFields.officeSymbol, false);
        inputHelpers.showAndRequireInput(this.inputFields.associatedBody);
        inputHelpers.showAndRequireInput(this.inputFields.position);
    } else if (!isNaN(selectedOrganisation)) {
        inputsToHide = [this.inputFields.associatedBody];
        inputHelpers.showInput(this.inputFields.officeSymbol, false);
        inputHelpers.showAndRequireInput(this.inputFields.group);
    } else {
        inputsToHide = [
            this.inputFields.associatedBody,
            this.inputFields.officeSymbol,
            this.inputFields.group
        ];
    }

    inputHelpers.hideInputs(inputsToHide);

    this.updateOfficeSymbolDropdown(selectedOrganisation);
    this.getValidUserTypes();
}

RequestAccessDetailsFormHandler.prototype.onAssociatedBodyChange = function () {
    /// <summary>Event handler for when the Support Staff field is changed. Shows other inputs depending on selection.</summary>

    this.getValidUserTypes();
}

RequestAccessDetailsFormHandler.prototype.onAssociatedBodyHide = function () {
    /// <summary>Event handler for when the Associated Body field is hidden.</summary>

    inputHelpers.removeReadonlySelectList(this.inputFields.userType);
}

// =======================================
// HELPER FUNCTIONS
// =======================================
RequestAccessDetailsFormHandler.prototype.getValidUserTypes = function () {
    /// <summary>Retrieve the valid user types for the request via AJAX.</summary>

    inputHelpers.hideInput(this.inputFields.userType);
    this.inputFields.userType.empty();

    var containingForm = this.inputFields.userType.closest('form');

    $.ajax({
        method: 'POST',
        url: this.inputFields.userType.data('usertype-endpoint'),
        dataType: 'json',
        data: containingForm.serialize()
    }).done($.proxy(this.getValidUserTypesDoneCallback, this));
}

RequestAccessDetailsFormHandler.prototype.getValidUserTypesDoneCallback = function (json) {
    /// <summary>.done() callback for the AJAX call made in getValidUserTypes.</summary>
    /// <param name="json">Data returned from the server.</param>

    if (json.Success) {
        // Only repopulate / show if some user types are returned.
        if (json.Values.length !== 0) {
            this.repopulateSelectList(this.inputFields.userType, json.Values);
            inputHelpers.showAndRequireInput(this.inputFields.userType);
        }
    } else {
        alert('An error has occurred. Please refresh the page and try again.');
    }
}

RequestAccessDetailsFormHandler.prototype.repopulateSelectList = function (selectList, values) {
    /// <summary>Remove and replace all elements within an input select list.</summary>
    /// <param name="selectList" type="Object">The jQuery select list object to refresh.</param>
    /// <param name="values" type="Object">The values to replace the select list with. All values must have a property named 'Value' and 'Text'.</param>

    selectList.append($('<option/>'));
    $.each(values, function (key, value) {
        RequestAccessDetailsFormHandler.appendSelectListItem(selectList, value.Value, value.Text);
    });
}

RequestAccessDetailsFormHandler.appendSelectListItem = function (selectList, value, itemName) {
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
