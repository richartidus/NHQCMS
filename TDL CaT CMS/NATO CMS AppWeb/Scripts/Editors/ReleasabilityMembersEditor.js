"use strict";
function ReleasabilityMembersEditor(editor) {
    /// <summary>Functions needed for the ReleasabilityMembersViewModel editors.</summary>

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
        /// <summary>Hides nations that are selected via a community on editor load.</summary>

        $(m_editor).find(".community-table :checked").each(function () {
            $(m_editor).find(".nation-table").find("[data-linked_id=" + $(this).data("id") + "]").each(function () {
                $(this).toggle();
                $(this).find(":checkbox").prop("checked", false);
            });
        });
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>
        
        $(m_editor).find(".community-table :checkbox").click(this.onCommunityClick);
    }

    this.onCommunityClick = function () {
        /// <summary>Shows/hides relevant nations when a community is selected/unselected.</summary>

        var nationRows = m_self.getNationsInCommunity($(this).data("id"));
        nationRows.each(function () {
            $(this).toggle();
            $(this).find(":checkbox").prop("checked", false);
        });
    }

    this.getNationsInCommunity = function (communityId) {
        /// <summary>Gets the nation rows that are connected to a community.</summary>
        /// <param name="communityId" type="Number">ID of the community to find nations of.</param>
        /// <returns type="Array">Array of jQuery objects; each object is a nation row.</returns>

        var NATION_TABLE_SELECTOR = ".nation-table";
        var nationRows = $(m_editor).find(NATION_TABLE_SELECTOR).find("[data-linked_id=" + communityId + "]");

        return nationRows;
    }
}

var releasabilityMembersEditorHelpers = {
    initialiseAll: function () {
        /// <summary>Initialises all ReleasabilityMembersViewModel editors on the page.</summary>

        var EDITOR_SELECTOR = ".releasability-members-editor";
        var allEditors = $(EDITOR_SELECTOR);

        allEditors.each(function (index, editor) {
            var editorJsInstance = new ReleasabilityMembersEditor(editor);
            editorJsInstance.initialiseEditor();
        });
    }
};

$(document).ready(function () {
    //Initialise all ReleasabilityMembersViewModel editors once the page is ready.
    releasabilityMembersEditorHelpers.initialiseAll();
});
