"use strict";
function MatrixTableEditor(editor) {
    /// <summary>Functions needed for the ReleasabilityMembersViewModel editors.</summary>
    /// <param name="editor">The matrix editor to enabled JavaScript on.</param>

    /// <field name="m_self" type="Object">Reference to this object for use in event callbacks.</field>
    var m_self = this;

    /// <field name="m_editor" type="Object">jQuery object of the editor.</field>
    var m_editor = editor;

    this.initialiseEditor = function () {
        /// <summary>Initialises initial values and adds event handlers.</summary>

        this.setInitialValues();
        this.addEventHandlers();
    }

    this.setInitialValues = function () {
        /// <summary>Makes cells green if they are checked on load.</summary>

        $(m_editor).find('input[type="checkbox"]:checked').each(function () {
            m_self.toggleCellColor($(this).parent(), true);
        });

        $(m_editor).find('input[type="checkbox"]:disabled').each(function () {
            m_self.toggleCellColor($(this).parent(), false, true);
        });
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>

        $(m_editor).find(".checkbox-cell").click(this.onCheckboxCellClick);
        $(m_editor).find(".checkbox-cell :checkbox").change(this.onCheckboxChange);
    }

    this.onCheckboxCellClick = function (event) {
        /// <summary>Changes the check box and cell color on cell click.</summary>
        /// <param name="event">jQuery event details for the event.</param>

        var checkbox = $(this).find(":checkbox");

        //Only continue if the check box itself hasn't been clicked (click will be handled twice otherwise) 
        //and if the check box isn't disabled.
        if (event.target !== checkbox[0] && !checkbox.is("[disabled]")) {
            if (checkbox.prop("checked")) {
                checkbox.removeProp("checked");
                m_self.toggleCellColor(checkbox.parent(), false);
            } else {
                checkbox.prop("checked", "checked");
                m_self.toggleCellColor(checkbox.parent(), true);
            }
        }
    }

    this.onCheckboxChange = function () {
        /// <summary>Changes the cell color on check box change.</summary>

        if ($(this).is("[disabled]")) {
            m_self.toggleCellColor($(this).parent(), false, true);
        } else if ($(this).prop("checked")) {
            m_self.toggleCellColor($(this).parent(), true);
        } else {
            m_self.toggleCellColor($(this).parent(), false);
        }
    }

    this.toggleCellColor = function (cell, isChecked, isDisabled) {
        /// <summary>Sets the background color of a cell.</summary>
        /// <param name="cell">jQuery object of the cell to change the color of.</param>
        /// <param name="isSelected">If the cell is checked or not.</param>

        if (isDisabled) {
            cell.addClass("warning");
        } else if (isChecked) {
            cell.removeClass("danger").addClass("success");
        } else {
            cell.addClass("danger").removeClass("success");
        }
    }
}

MatrixTableEditor.initialise = function (container) {
    /// <summary>Initialises a MatrixTableEditorModel editor.</summary>
    /// <param name="container" type="Object">jQuery object of the editor container.</param>
    /// <returns type="Object">The created editor JS object.</returns>

    var editorJsInstance = new MatrixTableEditor(container);
    editorJsInstance.initialiseEditor();

    return editorJsInstance;
}
