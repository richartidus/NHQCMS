'use strict';
function ActioneeEditor(editor) {
    /// <summary>Functions needed for the ActioneeViewModel editors.</summary>
    /// <param name="editor">The editor to enabled JavaScript on.</param>

    /// <field name="_self" type="Object">Reference to this object for use in event callbacks.</field>
    var _self = this;

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = editor;

    this.initialiseEditor = function () {
        /// <summary>Initialises event handlers.</summary>

        this.addEventHandlers();
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>

        $(_editor).find('.actionee-chooser').on('scroll', this.onActioneeChooserScroll);
        $(_editor).find('.actionee-chooser :checkbox').change(this.onActioneeChange);
    }

    this.onActioneeChooserScroll = function () {
        /// <summary>Event handler for when one of the actionee lists is scrolled.</summary>

        var listBeingScrolled = $(this);

        // Only scroll the other list if the list being scrolled has the cursor in it (this prevents scrollTop from
        // being called on the list that isn't being scrolled).
        if (listBeingScrolled.is(':hover')) {
            var otherList = _self.getOtherActioneeList(listBeingScrolled);
            otherList.scrollTop(listBeingScrolled.scrollTop());
        }
    }

    this.onActioneeChange = function () {
        /// <summary>Event handler for when a checkbox in an actionee list is changed.</summary>

        var changedCheckbox = $(this);

        // Only update the other list if the actionee was checked (does not matter if actionee was unchecked).
        if (changedCheckbox.is(':checked')) {
            _self.uncheckActioneeInOtherList(changedCheckbox);
        }
    }

    this.uncheckActioneeInOtherList = function (checkedCheckbox) {
        /// <summary>Unchecks the same actionee in the other list.</summary>
        /// <param name="checkedCheckbox" type="Object">
        /// jQuery object of the actionee checkbox that was checked.
        /// </param>

        var checkedActioneeId = _self.getActioneeListItemHiddenInput(checkedCheckbox).val();

        // Get the list containing the checked actionee, and determine the other list.
        var containingList = checkedCheckbox.closest('.actionee-chooser');
        var listToUpdate = _self.getOtherActioneeList(containingList);

        // Find the hidden value input in the other list with the same value as the checked hidden input,
        // then get the associated checkbox and uncheck it.
        var associatedValueInput = _self.getActioneeHiddenInputByValue(listToUpdate, checkedActioneeId);
        var checkboxToUpdate = _self.getActioneeListItemCheckbox(associatedValueInput);
        checkboxToUpdate.removeAttr('checked');
    }

    this.getActioneeListItemHiddenInput = function (checkbox) {
        /// <summary>Gets the hidden input containing the value associated with the passed checkbox.</summary>
        /// <param name="checkbox" type="Object">
        /// jQuery object of the checkbox to get the associated value input for.
        /// </param>
        /// <returns type="Object">jQuery object of the hidden value input.</returns>

        return $('#' + checkbox.data('associatedidinput'));
    }

    this.getOtherActioneeList = function (currentList) {
        /// <summary>Gets the other actionee list from the passed list.</summary>
        /// <param name="currentList" type="Object">The current list an action is taking place in.</param>
        /// <returns type="Object">jQuery object of the other list.</returns>

        var includedActioneesList = _editor.find('.included-actionees-container').find('.actionee-chooser');
        var exemptActioneesList = _editor.find('.exempt-actionees-container').find('.actionee-chooser');;

        var otherList = exemptActioneesList;
        if (currentList.is(otherList)) {
            otherList = includedActioneesList;
        }

        return otherList;
    }

    this.getActioneeHiddenInputByValue = function (parent, value) {
        /// <summary>Finds the hidden input containing the provided value.</summary>
        /// <param name="parent" type="object">jQuery object of the parent element to find the input within.</param>
        /// <param name="value" type="string">Value to find the input with.</param>
        /// <returns type="Object">jQuery object of hidden inputs with the same provided value.</returns>

        return parent.find('input[type="hidden"][value="' + value + '"]');
    }

    this.getActioneeListItemCheckbox = function (valueInput) {
        /// <summary>Gets the checkbox associated with the passed hidden value input.</summary>
        /// <param name="valueInput" type="Object">
        /// jQuery object of the hidden value input to get the checkbox for.
        /// </param>
        /// <returns type="Object">jQuery object of the checkbox.</returns>

        return $('#' + valueInput.data('associatedcheckboxinput'));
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
