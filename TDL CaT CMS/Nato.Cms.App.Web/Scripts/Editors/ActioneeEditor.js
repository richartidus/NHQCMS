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
            this.toggleIncludedActioneesList(includeAllActioneesChecked);
        }
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>

        $(_editor).find('.include-all-actionees-checkbox').change(this.onIncludeAllActioneesChange);
    }

    this.onIncludeAllActioneesChange = function() {
        /// <summary>Event handler for when the Include All Actionees checkbox is changed.</summary>

        var includeAll = $(this).prop('checked');
        _self.toggleIncludedActioneesList(includeAll);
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

        // Fire the change events manually, since programatically changing the checked property does not raise the
        // change event.
        listCheckboxes.change();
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
