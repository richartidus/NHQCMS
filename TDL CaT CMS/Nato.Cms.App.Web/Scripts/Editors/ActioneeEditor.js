'use strict';
function ActioneeEditor(editor) {
    /// <summary>Functions needed for the ActioneeViewModel editors.</summary>
    /// <param name="editor">The editor to enabled JavaScript on.</param>

    /// <field name="_self" type="Object">Reference to this object for use in event callbacks.</field>
    var _self = this;

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    this.initialiseEditor = function () {
        /// <summary>Initialises initial values and adds event handlers.</summary>

        this.setInitialValues();
        this.addEventHandlers();
    }

    this.setInitialValues = function () {
        /// <summary>Sets up the Included actionees list depending on the value of Include All Actionees.</summary>

        var includeAllActioneesChecked = $(_editor).find('.include-all-actionees-checkbox').prop('checked');
        if (includeAllActioneesChecked) {
            // If Include All Actionees is checked, we need to check and disable every actionee in the Included list.
            _self.toggleIncludedActioneesList(includeAllActioneesChecked);
        }

        _self.updateSummary();
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>

        $(_editor).find('.include-all-actionees-checkbox').change(this.onIncludeAllActioneesChange);
        $(_editor).find('.included-actionees-container :checkbox').change(this.onActioneeCheckboxChange);
    }

    this.onIncludeAllActioneesChange = function() {
        /// <summary>Event handler for when the Include All Actionees checkbox is changed.</summary>

        var includeAll = $(this).prop('checked');
        _self.toggleIncludedActioneesList(includeAll);
    }

    this.onActioneeCheckboxChange = function () {
        /// <summary>Event handler for when an actionee checkbox is changed.</summary>

        _self.updateSummary();
    }

    this.toggleIncludedActioneesList = function (checkAndDisable) {
        /// <summary>Checks or unchecks all actionees in the Included list.</summary>
        /// <param name="checkAndDisable" type="Boolean">
        /// True to check and disable all actioneees. False to uncheck and enable actionees.
        /// </param>

        // Get all checkboxes (actionees) within the included list.
        var listCheckboxes = _editor.find('.included-actionees-container :checkbox');

        // Set the checked / disabled state depending on the parameter passed in to the method.
        listCheckboxes.prop('checked', checkAndDisable);
        listCheckboxes.prop('disabled', checkAndDisable);

        // Update CSS classes / styling on the table cell containing the actionee.
        var listTableCells = listCheckboxes.closest('td');
        if (checkAndDisable) {
            listTableCells.addClass('disabled');
        } else {
            listTableCells.removeClass('disabled');
        }

        _self.updateSummary();
    }

    this.updateSummary = function () {
        /// <summary>Updates the summary lists for actioneees that are included / self-exempt.</summary>

        var includedSummaryElement = _editor.find('.actionee-summary-included');
        includedSummaryElement.empty();

        var checkedIncludedActionees = _self.getIncludedActioneeCheckboxes();

        if (checkedIncludedActionees.length === 0) {
            includedSummaryElement.text('None');
        } else {
            var actioneeListString = _self.concatLabelTexts(checkedIncludedActionees);

            if ($('.include-all-actionees-checkbox').prop('checked')) {
                includedSummaryElement.text('All Nations and SCs (' + actioneeListString + ')');
            } else {
                includedSummaryElement.text(actioneeListString);
            }
        }
    }

    this.getIncludedActioneeCheckboxes = function () {
        /// <summary>Gets all actionee checkboxes which are checked (included).</summary>
        /// <returns type="Object">jQuery object of all actionee checkboxes which are checked.</returns>

        return _editor.find('.included-actionees-container :checkbox:checked');
    }

    this.concatLabelTexts = function (checkboxInputs) {
        /// <summary>Concatenates all the values from the label-text data element on an object of checkboxes.</summary>
        /// <returns type="String">Concatenated list separated with commas and spaces.</returns>

        var concattedLabelTexts = '';

        $.each(checkboxInputs, function (index, element) {
            // Get the label from the data attribute, and append to the string.
            concattedLabelTexts += $(element).data('label-text');

            if (index !== checkboxInputs.length - 1) {
                // Not the last label, append a comma and space.
                concattedLabelTexts += ', ';
            }
        });

        return concattedLabelTexts;
    }
}

ActioneeEditor.initialise = function (container) {
    /// <summary>Initialises a ActioneeEditor editor.</summary>
    /// <param name="container" type="Object">jQuery object of the editor container.</param>
    /// <returns type="Object">The created editor JS object.</returns>

    var editorJsInstance = new ActioneeEditor(container);
    editorJsInstance.initialiseEditor();

    return editorJsInstance;
}
