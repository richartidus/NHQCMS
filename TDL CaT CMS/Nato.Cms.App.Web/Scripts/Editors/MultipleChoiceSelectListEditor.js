'use strict';
function MultipleChoiceSelectListEditor(editor, selectedItems) {
    /// <summary>Functions needed for the MultipleChoiceSelectListModel editors.</summary>
    /// <param name="editor">The editor to enable JavaScript on.</param>
    /// <param name="selectedValues">(Optional) selected values to set.</param>

    /// <field name="_self" type="Object">List of items to preselect.</field>
    var _selectedItems = selectedItems;

    /// <field name="_self" type="Object">Reference to this object for use in event callbacks.</field>
    var _self = this;

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    /// <field name="_dropDown" type="Object">jQuery object of the drop-down input in the editor.</field>
    var _dropDown = _editor.find('select');

    /// <field name="_selectedItemsString" type="Object">jQuery object of the hidden input element that contains the selected values.</field>
    var _selectedItemsString = _editor.find('.selected-values-string');

    /// <field name="_selectedList" type="Object">jQuery object of the list which shows the selected values.</field>
    var _selectedList = _editor.find('.selected-list');

    /// <field name="_selectedValuesInput" type="Object">Keep track of which values have been selected.</field>
    var _selectedValuesInput = new Array();

    this.initialiseEditor = function () {
        /// <summary>Initialises initial values and adds event handlers.</summary>

        this.setInitialValues();
        this.addEventHandlers();
        this.setSelectedValues();
    }

    this.setInitialValues = function () {
        /// <summary>Populates the list with any previously selected values.</summary>

        var currentValues = _selectedItemsString.val();
        if (currentValues.length > 0) {
            _selectedValuesInput = currentValues.split(';');
        }

        _self.updateSelectedList();
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>

        $(_editor).find('.add-button').click(this.addSelection);

        // Remove buttons are added when a value is selected; delegate the event handler so new buttons are assigned.
        $(_selectedList).delegate('.remove-button', 'click', this.removeSelection);
    }

    this.addSelection = function () {
        /// <summary>Adds the value to the selected list.</summary>

        // Has a user been selected?
        var userId = _dropDown.val();
        if (userId) {

            // Has this user already been added?
            if ($.inArray(userId, _selectedValuesInput) < 0) {
                // Add value to array and serialize.
                _selectedValuesInput.push(userId);
                _selectedItemsString.val(_selectedValuesInput.join(';'));

                // De-select the drop-down value.
                _dropDown.val('');

                // Update the display list.
                _self.updateSelectedList();
            }
        }
    }

    this.setSelectedValues = function () {
        /// <summary>Adds selected values passed into the main class.</summary>
        if (_selectedItems !== null) {
            _selectedItems.forEach(function (item) {
                $(_editor).find('.multipleChoice-dropdown').val(item).trigger("chosen:updated");
                _self.addSelection();
            });
            _self.updateSelectedList();
        }
    }

    this.removeSelection = function () {
        /// <summary>Removes a value from the selected list.</summary>
        /// <remarks>This is an event handler. $(this) represents the object that triggered the event.</remarks>

        var userId = $(this).val();

        if (userId) {
            // Remove user from array and serialize.
            _selectedValuesInput = $.grep(_selectedValuesInput, function (value) { return value !== userId });
            _selectedItemsString.val(_selectedValuesInput.join(';'));

            // Update the display list.
            _self.updateSelectedList();
        }
    }

    this.updateSelectedList = function () {
        /// <summary>Populate the list with the currently selected items.</summary>

        // Clear the previous list.
        _selectedList.empty();

        // Add each selected value.
        _selectedValuesInput.forEach(
            function (value) {
                // Add to the display list.
                _selectedList.append(
                    '<li class="top-margin">' +
                    '   <button type="button" class="btn btn-xs btn-danger remove-button" style="margin-right:10px;" value="' + value + '">' +
                    '       <i class="fa fa-minus"></i>' +
                    '   </button>' +
                    '   ' + $(_dropDown).find('option[value="' + value + '"]').text() +
                    '</li>');
            });

        if (_selectedValuesInput.length === 0) {
            _selectedList.addClass('hide');
        } else {
            _selectedList.removeClass('hide');
        }
    }
}

MultipleChoiceSelectListEditor.initialise = function (container, selectedItems) {
    /// <summary>Initialises a MultipleChoiceSelectListEditor editor.</summary>
    /// <param name="container" type="Object">jQuery object of the editor container.</param>
    /// <returns type="Object">The created editor JS object.</returns>

    var editorJsInstance = new MultipleChoiceSelectListEditor(container, selectedItems);
    editorJsInstance.initialiseEditor();

    return editorJsInstance;
}
