'use strict';
function ActioneeEditor(editor) {
    /// <summary>Functions needed for the ActioneeViewModel editors.</summary>
    /// <param name="editor">The editor to enabled JavaScript on.</param>

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    this.initialiseEditor = function () {
        /// <summary>Initialises event handlers.</summary>

        this.addEventHandlers();
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>

        $(_editor).find('.include-all-actionees-checkbox').change(this.onIncludeAllActioneesChange);
    }

    this.onIncludeAllActioneesChange = function() {
        /// <summary>Event handler for when the Include All Actionees checkbox is changed.</summary>

        var includeAll = $(this).prop('checked');

        // Get all checkboxes within the included editor and mark them as checked.
        var listCheckboxes = _editor.find('.included-actionees-container :checkbox');
        listCheckboxes.prop('checked', includeAll);
        listCheckboxes.prop('disabled', includeAll);
        if (includeAll) {
            listCheckboxes.closest('td').addClass('disabled');
        } else {
            listCheckboxes.closest('td').removeClass('disabled');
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
