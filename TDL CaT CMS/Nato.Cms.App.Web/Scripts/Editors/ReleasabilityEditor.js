'use strict';
function ReleasabilityEditor(editor) {
    /// <summary>Functions needed for the Releasability editors.</summary>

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
        /// <summary>Shows / hides Originators Choice options depending on initial editor values.</summary>

        this.onReleasabilityChange();
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>

        $(_editor).find('.releasability-dropdown').change(this.onReleasabilityChange);
    }

    this.onReleasabilityChange = function () {
        /// <summary>Shows/hides relevant nations when a community is selected/unselected.</summary>

        var originatorsChoiceSelected = $(_editor).find('.releasability-dropdown').val() === '-1';

        if (originatorsChoiceSelected) {
            $('.originators-choice-container').removeClass('hide');
        } else {
            $('.originators-choice-container').addClass('hide');
        }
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
