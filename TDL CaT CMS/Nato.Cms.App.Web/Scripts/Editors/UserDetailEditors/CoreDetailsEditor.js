"use strict";

function UserDetailsEditor(inputFields, isAccessRequest) {
    /// <summary>Handler for client-side functionality of user details.</summary>
    /// <param name="inputFields">Object containing the inputs of the form.</param>

    /// <field name="_self" type="Object">Reference to this object for use in event callbacks and functions.</field>
    var _self = this;

    /// <field name="_inputFields" type="Object">Object containing jQuery objects of the input fields.</field>
    var _inputFields = inputFields;

    /// <field name="_isAccessRequest" type="Boolean">True if editor is for an access request; false for updating existing details.</field>
    var _isAccessRequest = isAccessRequest;

    /// <field name="_initialNationalities" type="Text">Initial HTML in the Nationalities input.</field>
    var _initialNationalities;

    // =======================================
    // EDITOR INITIALISATION
    // =======================================
    this.initialiseEditor = function () {
        /// <summary>Initialises initial values and adds event handlers.</summary>

        _self.validateInputFields();
        _self.storeNationalityInitialState();
        _self.showInputsWithValues();
        _self.bindEventHandlers();
    }

    this.validateInputFields = function () {
        /// <summary>Validates that the input fields passed to this class contains all required inputs.</summary>

        var expectedInputs = [
            "status",
            "subStatus",
            "rank",
            "title",
            "organisation",
            "position",
            "militaryService"
        ];

        if (_isAccessRequest) {
            expectedInputs.push("nationality", "natoOrganisation", "associatedBody", "group", "userType");
        }

        if (typeof _inputFields !== "object") {
            throw new Error("inputFields is not an object of inputs.");
        }

        jQuery.each(expectedInputs, function (index, expectedInput) {
            if (typeof _inputFields[expectedInput] === "undefined") {
                throw new Error("The '" + expectedInput + "' input field is undefined.");
            }
        });
    }

    this.storeNationalityInitialState = function () {
        /// <summary>Stores the current HTML of the Nationality input into the intialNationalities variable.</summary>

        if (_isAccessRequest) {
            _initialNationalities = _inputFields.nationality.html();
        }
    }

    this.showInputsWithValues = function () {
        /// <summary>Shows hidden status inputs that have data in them. For use on page load (e.g. when server returns form with model errors).</summary>

        var inputsToCheck = [
            _inputFields.subStatus,
            _inputFields.rank,
            _inputFields.title,
            _inputFields.organisation,
            _inputFields.position,
            _inputFields.militaryService
        ];
        if (_isAccessRequest) {
            inputsToCheck.push(_inputFields.natoOrganisation, _inputFields.associatedBody, _inputFields.group, _inputFields.userType);
        }

        jQuery.each(inputsToCheck, function (index, input) {
            if (input.val() !== "" || input.hasClass("input-validation-error")) {
                inputHelpers.showInput(input);
            }
        });
    }

    this.bindEventHandlers = function () {
        /// <summary>Attaches event handlers to DOM objects that need them.</summary>

        _inputFields.status.change(_self.onStatusChange);
        _inputFields.subStatus.change(_self.onSubStatusChange);
        _inputFields.natoOrganisation.change(_self.onNatoOrganisationChange);

        if (_isAccessRequest) {
            _inputFields.group.change(_self.onGroupNationalityChange);
            _inputFields.nationality.change(_self.onGroupNationalityChange);
            _inputFields.associatedBody.change(_self.onAssociatedBodyChange);
            _inputFields.associatedBody.on('hide', _self.onAssociatedBodyHide);
        }
    }

    // =======================================
    // EVENT HANDLERS
    // =======================================
    this.onStatusChange = function () {
        /// <summary>Event handler for when the Status field is changed. Updates/hides/shows other inputs depending on selection.</summary>

        var selectedStatus = inputHelpers.getValueAsInt(_inputFields.status);

        var inputsToHide = [
            _inputFields.rank,
            _inputFields.title,
            _inputFields.subStatus,
            _inputFields.militaryService];
        if (_isAccessRequest) {
            inputsToHide.push(
                _inputFields.natoOrganisation,
                _inputFields.associatedBody,
                _inputFields.group,
                _inputFields.userType);
        }
        if (selectedStatus === Enum.Statuses.NATO || isNaN(selectedStatus)) {
            inputsToHide.push(_inputFields.organisation, _inputFields.position);
        }
        inputHelpers.hideInputs(inputsToHide);

        var inputsToRequire = [];
        switch (selectedStatus) {
            case Enum.Statuses.National:
                inputsToRequire = [
                    _inputFields.subStatus,
                    _inputFields.organisation,
                    _inputFields.position
                ];
                if (_isAccessRequest) {
                    inputsToRequire.push(_inputFields.group, _inputFields.userType);
                }
                break;
            case Enum.Statuses.NATO:
                inputsToRequire = [
                    _inputFields.subStatus,
                    _inputFields.position
                ];
                if (_isAccessRequest) {
                    inputsToRequire.push(_inputFields.natoOrganisation);
                }
                break;
            case Enum.Statuses.Industry:
                inputsToRequire = [
                    _inputFields.title,
                    _inputFields.organisation,
                    _inputFields.position
                ];
                if (_isAccessRequest) {
                    inputsToRequire.push(_inputFields.group, _inputFields.userType);
                }
                break;
        }

        jQuery.each(inputsToRequire, function (index, input) {
            inputHelpers.showAndRequireInput(input);
        });

        _self.updateNationalityDropdown(selectedStatus);
    }

    this.onSubStatusChange = function () {
        /// <summary>Event handler for when the SubStatus field is changed. Updates/hides/shows other inputs depending on selection.</summary>

        var inputsToHide = [
            _inputFields.rank,
            _inputFields.title,
            _inputFields.militaryService
        ];
        inputHelpers.hideInputs(inputsToHide);

        var selectedSubStatus = inputHelpers.getValueAsInt(_inputFields.subStatus);

        switch (selectedSubStatus) {
            case Enum.SubStatuses.Military:
                inputHelpers.showAndRequireInput(_inputFields.rank);
                inputHelpers.showAndRequireInput(_inputFields.militaryService);
                break;
            case Enum.SubStatuses.Civilian:
                inputHelpers.showAndRequireInput(_inputFields.title);
                break;
        }
    }

    this.onNatoOrganisationChange = function () {
        /// <summary>Event handler for when the NATO Organisation field is changed. Updates/hides/shows other inputs depending on selection.</summary>

        var selectedOrganisation = inputHelpers.getValueAsInt(_inputFields.natoOrganisation);

        var inputsToHide = [];
        if (selectedOrganisation === Enum.NatoOrganisations.NHQC3S) {
            inputsToHide = [
                _inputFields.group,
                _inputFields.userType
            ];
            inputHelpers.showAndRequireInput(_inputFields.associatedBody);
            inputHelpers.showAndRequireInput(_inputFields.position);
        } else if (!isNaN(selectedOrganisation)) {
            inputsToHide = [_inputFields.associatedBody];
            inputHelpers.showAndRequireInput(_inputFields.group);
            inputHelpers.showAndRequireInput(_inputFields.userType);
        } else {
            inputsToHide = [
                _inputFields.associatedBody,
                _inputFields.group,
                _inputFields.userType];
        }

        inputHelpers.hideInputs(inputsToHide);
    }

    this.onGroupNationalityChange = function () {
        /// <summary>Event handler for when the Group or Nationality fields are changed. Reloads User Types field from server.</summary>

        var selectedGroup = inputHelpers.getValueAsInt(_inputFields.group);
        var selectedNationality = inputHelpers.getValueAsInt(_inputFields.nationality);
        _inputFields.userType.empty();

        if (selectedGroup && selectedNationality) {
            _self.getValidUserTypes();
        }
        else {
            inputHelpers.hideInput(_inputFields.userType);
        }
    }

    this.onAssociatedBodyChange = function () {
        /// <summary>Event handler for when the Support Staff field is changed. Shows other inputs depending on selection.</summary>

        var selectedSupportStaff = inputHelpers.getValueAsInt(_inputFields.associatedBody);
        _inputFields.userType.empty();
        if (!isNaN(selectedSupportStaff)) {
            _self.getValidUserTypes();
        }
    }

    this.onAssociatedBodyHide = function () {
        /// <summary>Event handler for when the Associated Body field is hidden.</summary>

        inputHelpers.removeReadonlySelectList(_inputFields.userType);
    }

    // =======================================
    // HELPER FUNCTIONS
    // =======================================
    this.repopulateSelectList = function (selectList, values) {
        /// <summary>Remove and replace all elements within an input select list.</summary>
        /// <param name="selectList" type="Object">The jQuery select list object to refresh.</param>
        /// <param name="values" type="Object">
        /// The values to replace the select list with. All values must have a property named 'Value' and 'Text'.
        /// </param>

        selectList.append($("<option/>"));
        $.each(values, function (key, value) {
            _self.appendSelectListItem(selectList, value.Value, value.Text);
        });
    }

    this.appendSelectListItem = function (selectList, value, itemName) {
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

    this.getValidUserTypes = function () {
        /// <summary>Retrieve the valid user types for the request via AJAX.</summary>

        var containingForm = _inputFields.userType.closest("form");

        $.ajax({
            method: "POST",
            url: _inputFields.userType.data("usertype-endpoint"),
            dataType: "json",
            data: containingForm.serialize()
        }).done(function (json) {
            if (json.Success) {
                _self.repopulateSelectList(_inputFields.userType, json.Values);
                inputHelpers.showInput(_inputFields.userType);
            } else {
                alert("An error has occurred. Please refresh the page and try again.");
            }
        });
    }

    this.updateNationalityDropdown = function (selectedStatus) {
        /// <summary>Restores the initial state of the Nationality input and then removes nations depending on selected Status.</summary>
        /// <param name="selectedStatus" type="Number">The Status enum value that is currently selected.</param>

        if (_isAccessRequest) {
            _inputFields.nationality.html(_initialNationalities);

            if (selectedStatus === Enum.Statuses.NATO) {
                _inputFields.nationality
                    .children("option")
                    .not("option[value='']") // To keep blank first option.
                    .not("option[data-natomember='True']") // To keep NATO nations only.
                    .remove();
            }
        }
    }
}