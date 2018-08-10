'use strict';
function ClassificationEditor(editor, publicName) {
    /// Functions needed for the classification editor.

    /// The editor.
    var _editor = editor;

    /// The name of the Public classification.
    var _publicName = publicName;

    this.initialiseEditor = function () {
        /// triggers the Classification change event for document updating instances.
        this.onClassificationChange();
    }

    this.onClassificationChange = function () {
        /// Fires events on classification change.

        if ($('.classification-dropdown').find(":selected").text() === publicName) {
            $(document).trigger('publicClassificationSelected');
            $('#publicClassificationConfirmationModal').modal('show');
        }
        else if ($('.classification-dropdown').find(":selected").text() !== publicName) {
            $(document).trigger('publicClassificationNotSelected');
        }
    }
}

ClassificationEditor.initialise = function (editor, publicName) {
    /// Initialises the provided classification editor.

    var editorJsInstance = new ClassificationEditor(editor, publicName);
    editorJsInstance.initialiseEditor();

    return editorJsInstance;
}