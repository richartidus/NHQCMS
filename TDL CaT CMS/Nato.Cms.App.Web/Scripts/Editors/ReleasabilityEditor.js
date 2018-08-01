'use strict';
function ReleasabilityEditor(editor, modalEditor, noneName) {
    /// Functions needed for the Releasability editors.

    /// <field name="_self" type="Object">Object of the current instance.</field>
    var _self = this;

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    /// <field name="_noneName" type="String">The name of the None releasability.</field>
    var _noneName = noneName;

    /// <field name="_modalEditor" type="Boolean">True if originators choice options appear in a modal. False if inline.</field>
    var _modalEditor = modalEditor;

    this.initialiseEditor = function () {
        /// Initialises initial values and adds event handlers.

        this.setInitialValues();
        this.addEventHandlers();
    }

    this.setInitialValues = function () {
        /// Shows / hides Originators Choice options depending on initial editor values.

        this.updateOriginatorsChoiceVisibility();
    }

    this.addEventHandlers = function () {
        /// Attaches event handlers to the editor.

        $(_editor).find('.releasability-dropdown').change(this.updateOriginatorsChoiceVisibility);

        $(document).on('publicClassificationSelected', $(document), function () {
            /// Sets the selected value to 'None' and disables the dropdown.

            $(_editor).find('.releasability-dropdown option:contains(None)').prop('selected', true);
            $(_editor).find('.releasability-dropdown').attr('disabled', 'disabled');
            _self.updateOriginatorsChoiceVisibility();
        });

        $(document).on('publicClassificationNotSelected', $(document), function () {
            /// Removed the selected property and enables the drop down again.

            $(_editor).find('.releasability-dropdown').removeAttr('disabled', 'disabled');
            $(_editor).find('.releasability-dropdown option:contains(None)').removeAttr('selected', 'selected');
        });

        $('form').submit(function (sender) {
            if ($(sender.target).valid()) {
                if ($('.releasability-dropdown').find(":selected").text() === _noneName) {
                    $(".releasability-dropdown").removeAttr("disabled");
                    $(".releasability-dropdown").attr("readonly", "readonly");
                }
            }
        });
    }

    this.updateOriginatorsChoiceVisibility = function () {
        /// Shows/hides Originators Choice options depending on selected Releasability.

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

ReleasabilityEditor.initialise = function (container, modalEditor, noneName) {
    /// Initialises the provided Releasability editor.
    /// <param name="container" type="Object">jQuery object of the editor container.</param>
    /// <param name="modalEditor" type="Boolean">True if originators choice options appear in a modal. False if inline.</param>
    /// <returns type="Object">The created editor JS object.</returns>

    var editorJsInstance = new ReleasabilityEditor(container, modalEditor, noneName);
    editorJsInstance.initialiseEditor();

    return editorJsInstance;
}
