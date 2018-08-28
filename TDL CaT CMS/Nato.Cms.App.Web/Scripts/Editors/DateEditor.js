'use strict';

// DateEditor only has a static initialise method, but we still need an object to attach the init method to.
var DateEditor = {};

DateEditor.initialise = function (editorTextBox) {
    /// <summary>Initialises a Date editor using Bootstrap 3 Datepicker.</summary>
    /// <param name="editorTextBox" type="Object">jQuery object of the text box to attach the picker to.</param>

    editorTextBox.datetimepicker({
        format: 'DD/MM/YYYY',
        allowInputToggle: true,
        widgetParent: $('#date-time-picker-editor')
    });
}
