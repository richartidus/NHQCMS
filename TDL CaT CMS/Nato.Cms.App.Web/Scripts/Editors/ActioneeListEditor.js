'use strict';
function ActioneeListEditor(editor) {
    /// <summary>Functions needed for the ActioneeListViewModel editors.</summary>
    /// <param name="editor">The editor to enabled JavaScript on.</param>

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    this.initialiseEditor = function () {
        /// <summary>Initialises initial values and adds event handlers.</summary>

        this.addEventHandlers();
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>

        $(_editor).find('td').click(this.onCheckboxCellClick);
        $(_editor).find('.select-all').click(this.onSelectAllClick);
    }

    this.onCheckboxCellClick = function (event) {
        /// <summary>Changes the check box on cell click.</summary>
        /// <param name="event">jQuery event details for the event.</param>

        var label = $(this).find('label');
        var checkbox = $(this).find(':checkbox');

        // Only continue if the label or check box itself hasn't been clicked (click will be handled twice otherwise).
        if (event.target !== checkbox[0]
            && event.target !== label[0]) {
            if (checkbox.prop('checked')) {
                checkbox.removeProp('checked');
            } else {
                checkbox.prop('checked', 'checked');
            }

            // Fire the change event manually, since programatically changing the checked attribute does not raise the
            // change event.
            checkbox.change();
        }
    }

    this.onSelectAllClick = function () {
        /// <summary>Event handler for when the Select All button is clicked.</summary>

        // Get all checkboxes within the editor and mark them as checked.
        var listCheckboxes = _editor.find(':checkbox');
        listCheckboxes.prop('checked', true);

        // Fire the change event manually, since programatically changing the checked property does not raise the
        // change event.
        listCheckboxes.change();
    }
}

ActioneeListEditor.initialise = function (container) {
    /// <summary>Initialises a ActioneeListEditor editor.</summary>
    /// <param name="container" type="Object">jQuery object of the editor container.</param>
    /// <returns type="Object">The created editor JS object.</returns>

    var editorJsInstance = new ActioneeListEditor(container);
    editorJsInstance.initialiseEditor();

    return editorJsInstance;
}
