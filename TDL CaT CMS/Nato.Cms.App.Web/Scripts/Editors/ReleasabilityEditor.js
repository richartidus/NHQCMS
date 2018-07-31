'use strict';
function ReleasabilityEditor(editor, modalEditor) {
    /// <summary>Functions needed for the Releasability editors.</summary>

    /// <field name="_self" type="Object">Object of the current instance.</field>
    var _self = this;

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    /// <field name="_modalEditor" type="Boolean">True if originators choice options appear in a modal. False if inline.</field>
    var _modalEditor = modalEditor;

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

        $(document).on('publicClassificationSelected', $(document), function () {
            /// <summary>Sets the selected value to 'None' and disables the dropdown.</summary>

            $(_editor).find('.releasability-dropdown option:contains(None)').prop('selected', true);
            $(_editor).find('.releasability-dropdown').attr('disabled', 'disabled');
            _self.updateOriginatorsChoiceVisibility();
        });

        $(document).on('publicClassificationNotSelected', $(document), function () {
            /// <summary>Removed the selected property and enables the drop down again.</summary>

            $(_editor).find('.releasability-dropdown').removeAttr('disabled', 'disabled');
            $(_editor).find('.releasability-dropdown option:contains(None)').removeAttr('selected', 'selected');
        });
    }

    this.updateOriginatorsChoiceVisibility = function () {
        /// <summary>Shows/hides Originators Choice options depending on selected Releasability.</summary>

        var originatorsChoiceSelected = $(_editor).find('.releasability-dropdown').val() === '-1';

        if (_modalEditor) {
            var container = $(_editor).find('.members-modal-trigger').parent();
            if (originatorsChoiceSelected) {
                container.removeClass('hide');
            } else {
                container.addClass('hide');
            }
        } else {
            inputHelpers.changeFormGroupVisibility($(_editor).find('.releasability-members-editor'), originatorsChoiceSelected);
        }
    }
}

ReleasabilityEditor.initialise = function (container, modalEditor) {
    /// <summary>Initialises the provided Releasability editor.</summary>
    /// <param name="container" type="Object">jQuery object of the editor container.</param>
    /// <param name="modalEditor" type="Boolean">True if originators choice options appear in a modal. False if inline.</param>
    /// <returns type="Object">The created editor JS object.</returns>

    var editorJsInstance = new ReleasabilityEditor(container, modalEditor);
    editorJsInstance.initialiseEditor();

    return editorJsInstance;
}
