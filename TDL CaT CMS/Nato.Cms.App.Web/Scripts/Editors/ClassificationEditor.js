'use strict';
/**
 * @function ClassificationEditor - The main class for interaction with the Classification dropdown.
 * @param {string} publicName - The name of the Public Classification.
 */
function ClassificationEditor(publicName) {

    /**
     * @member _publicName - The name of the Public Classification.
     */
    var _publicName = publicName;

    /**
     * @function initialiseEditor - Ensures that the 'publicClassificationSelected' event is fired if the preselected
     * classification is the Public Classification.
     */
    this.initialiseEditor = function () {
        this.checkForPublicClassification();
    }

    /**
     * @function onClassificationChange - Called whenever the selected classification changes,
     * triggers events based on whether the public classification is selected or not.
     */
    this.onClassificationChange = function () {
        if ($('.classification-dropdown').find(":selected").text() === _publicName) {
            $(document).trigger('publicClassificationSelected');
            $('#publicClassificationConfirmationModal').modal('show');
        }
        else if ($('.classification-dropdown').find(":selected").text() !== _publicName) {
            $(document).trigger('publicClassificationNotSelected');
        }
    }

    /**
     * @function checkForPublicClassification - Called on initialiseEditor to ensure that if the preselected classification is
     * the Public Classification, it fires the 'publicClassificationSelected' event.
     */
    this.checkForPublicClassification = function () {
        if ($('.classification-dropdown').find(":selected").text() === _publicName) {
            $(document).trigger('publicClassificationSelected');
            $('#publicClassificationConfirmationModal').modal('show');
        }
    }
}

/**
 * @function initialise - Initializes the editor.
 * @param {string} publicName - The name of the Public Classification.
 */
ClassificationEditor.initialise = function (publicName) {
    var editorJsInstance = new ClassificationEditor(publicName);
    editorJsInstance.initialiseEditor();

    return editorJsInstance;
}