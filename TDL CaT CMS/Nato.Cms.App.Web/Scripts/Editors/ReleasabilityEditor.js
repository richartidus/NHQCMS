'use strict';
function ReleasabilityEditor(editor) {
    /// <summary>Functions needed for the Releasability editors.</summary>

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    this.initialiseEditor = function () {
        /// <summary>Initialises initial values and adds event handlers.</summary>

        this.setInitialValues();
        this.addEventHandlers();
    }

    this.setInitialValues = function () {
        /// <summary>Shows / hides Originators Choice options depending on initial editor values.</summary>

        this.updateOriginatorsChoiceVisibility();
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>

        $(_editor).find('.releasability-dropdown').change(this.updateOriginatorsChoiceVisibility);
    }

    this.updateOriginatorsChoiceVisibility = function () {
        /// <summary>Shows/hides Originators Choice options depending on selected Releasability.</summary>

        var originatorsChoiceSelected = $(_editor).find('.releasability-dropdown').val() === '-1';
        inputHelpers.changeFormGroupVisibility($(_editor).find('.releasability-members-editor'), originatorsChoiceSelected);
    }
}

ReleasabilityEditor.initialise = function (container) {
    /// <summary>Initialises the provided Releasability editor.</summary>
    /// <param name="container" type="Object">jQuery object of the editor container.</param>
    /// <returns type="Object">The created editor JS object.</returns>

    var editorJsInstance = new ReleasabilityEditor(container);
    editorJsInstance.initialiseEditor();

    return editorJsInstance;
}
