"use strict";
var inputHelpers, Enum;

// =======================================
// CONSTRUCTOR
// =======================================
function CoreUserDetailsFormHandler(inputFields) {
    /// <summary>Constructor for CoreUserDetailsFormHandler.</summary>
    /// <param name="inputFields" type="Object">Object containing the inputs of the form.</param>
    /// <remarks>Must call initialiseEditor to enable the handler.</remarks>

    this.inputFields = inputFields;
}

// =======================================
// EDITOR INITIALISATION
// =======================================
CoreUserDetailsFormHandler.prototype.initialiseEditor = function () {
    /// <summary>Initialises initial values and adds event handlers.</summary>

    this.validateInputFields();
    this.showInputsWithValues();
    this.bindEventHandlers();
}

CoreUserDetailsFormHandler.prototype.validateInputFields = function () {
    /// <summary>Validates that the input fields passed to this class contains all required inputs.</summary>

    if (typeof this.inputFields !== "object") {
        throw new Error("inputFields is not an object of inputs.");
    }

    var expectedInputs = [
        "status",
        "subStatus",
        "rank",
        "title",
        "natoGrade",
        "organisation",
        "position",
        "militaryService"
    ];
    jQuery.each(expectedInputs, $.proxy(CoreUserDetailsFormHandler.validateInput, this));
}

CoreUserDetailsFormHandler.prototype.showInputsWithValues = function () {
    /// <summary>Shows hidden status inputs that have data in them. For use on page load (e.g. when server returns form with model errors).</summary>

    var inputsToCheck = [
        this.inputFields.subStatus,
        this.inputFields.rank,
        this.inputFields.title,
        this.inputFields.natoGrade,
        this.inputFields.organisation,
        this.inputFields.position,
        this.inputFields.militaryService
    ];
    jQuery.each(inputsToCheck, $.proxy(CoreUserDetailsFormHandler.showNonBlankInput, this));
}

CoreUserDetailsFormHandler.prototype.bindEventHandlers = function () {
    /// <summary>Attaches event handlers to DOM objects that need them.</summary>

    this.inputFields.status.change($.proxy(this.onStatusChange, this));
    this.inputFields.subStatus.change($.proxy(this.onSubStatusChange, this));
}

// =======================================
// EVENT HANDLERS
// =======================================
CoreUserDetailsFormHandler.prototype.onStatusChange = function () {
    /// <summary>Event handler for when the Status field is changed. Updates/hides/shows other inputs depending on selection.</summary>

    var selectedStatus = inputHelpers.getValueAsInt(this.inputFields.status);

    var inputsToHide = [
        this.inputFields.rank,
        this.inputFields.title,
        this.inputFields.natoGrade,
        this.inputFields.subStatus,
        this.inputFields.delegation,
        this.inputFields.militaryService];
    if (selectedStatus === Enum.Statuses.NATO || selectedStatus === Enum.Statuses.MultinationalOrganisation || isNaN(selectedStatus)) {
        inputsToHide.push(this.inputFields.organisation, this.inputFields.position);
    }
    inputHelpers.hideInputs(inputsToHide);

    var inputsToRequire = [];
    switch (selectedStatus) {
        case Enum.Statuses.National:
            inputsToRequire = [
                this.inputFields.subStatus,
                this.inputFields.organisation,
                this.inputFields.delegation,
                this.inputFields.position
            ];
            break;
        case Enum.Statuses.NATO:
            inputsToRequire = [
                this.inputFields.subStatus,
                this.inputFields.position
            ];
            break;
        case Enum.Statuses.Industry:
            inputsToRequire = [
                this.inputFields.title,
                this.inputFields.organisation,
                this.inputFields.delegation,
                this.inputFields.position
            ];
            break;
        case Enum.Statuses.MultinationalOrganisation:
            inputsToRequire = [
                this.inputFields.subStatus,
                this.inputFields.position
            ];
            break;
    }

    jQuery.each(inputsToRequire, function (index, input) {
        inputHelpers.showAndRequireInput(input);
    });
}

CoreUserDetailsFormHandler.prototype.onSubStatusChange = function () {
    /// <summary>Event handler for when the SubStatus field is changed. Updates/hides/shows other inputs depending on selection.</summary>

    var inputsToHide = [
        this.inputFields.rank,
        this.inputFields.title,
        this.inputFields.natoGrade,
        this.inputFields.militaryService
    ];
    inputHelpers.hideInputs(inputsToHide);

    var selectedSubStatus = inputHelpers.getValueAsInt(this.inputFields.subStatus);

    switch (selectedSubStatus) {
        case Enum.SubStatuses.Military:
            inputHelpers.showAndRequireInput(this.inputFields.rank);
            inputHelpers.showAndRequireInput(this.inputFields.militaryService);
            break;
        case Enum.SubStatuses.Civilian:
            inputHelpers.showAndRequireInput(this.inputFields.title);

            // Only show NATO Grade input if Status is NATO.
            var selectedStatus = inputHelpers.getValueAsInt(this.inputFields.status);
            if (selectedStatus === Enum.Statuses.NATO || this.inputFields.status.val() === "NATO") {
                inputHelpers.showAndRequireInput(this.inputFields.natoGrade);
            }
            break;
    }
}

// =======================================
// HELPER FUNCTIONS
// =======================================
CoreUserDetailsFormHandler.showNonBlankInput = function (index, input) {
    /// <summary>Checks the passed input and shows it if it's not blank or has an error.</summary>
    /// <param name="index" type="Number">Index of the input in the array being iterated.</param>
    /// <param name="input" type="Object">jQuery object of the input to check.</param>

    if (input.val() !== "" || input.hasClass("input-validation-error")) {
        inputHelpers.showAndRequireInput(input);
    }
}

CoreUserDetailsFormHandler.validateInput = function (index, expectedInput) {
    /// <summary>Checks inputFields for the passed input name.</summary>
    /// <param name="index" type="Number">Index of the input in the array being iterated.</param>
    /// <param name="expectedInput" type="String">Name of the input to check for.</param>

    if (typeof this.inputFields[expectedInput] === "undefined") {
        throw new Error("The '" + expectedInput + "' input field is undefined.");
    }
}
