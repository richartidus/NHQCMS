"use strict";
function ReleasabilityMembersEditor(editor) {
    /// <summary>Functions needed for the ReleasabilityMembersViewModel editors.</summary>

    /// <field name="NATION_TABLE_SELECTOR" type="String">The selector for the nations table.</field>
    var NATION_TABLE_SELECTOR = ".nation-table";

    /// <field name="COMMUNITY_TABLE_SELECTOR" type="String">The selector for the communities table.</field>
    var COMMUNITY_TABLE_SELECTOR = ".community-table";

    /// <field name="COMMUNITY_ID_SELECTOR" type="String">The selector for the Community Id attribute on nation table rows.</field>
    var COMMUNITY_ID_SELECTOR = "data-linked_id";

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

        $(m_editor).find(COMMUNITY_TABLE_SELECTOR + " :checked").each(function () {
            var nationRowsToHide = m_self.getNationsInCommunity($(this).data("id"));
            nationRowsToHide.each(function () {
                $(this).toggle();
                $(this).find(":checkbox").prop("checked", false);
            });
        });
    }

    this.addEventHandlers = function () {
        /// <summary>Attaches event handlers to the editor.</summary>

        $(m_editor).find(COMMUNITY_TABLE_SELECTOR + " :checkbox").click(this.onCommunityClick);
    }

    this.onCommunityClick = function () {
        /// <summary>Shows/hides relevant nations when a community is selected/unselected.</summary>
        var isSelected = this.checked;

        var nationRows = m_self.getNationsInCommunity($(this).data("id"));
        nationRows.each(function () {
            if (isSelected) {
                $(this).hide();
            }
            else {
                if (!NationIsSelectedByCommunity($(this))) {
                    $(this).show();
                }
            }
            $(this).find(":checkbox:not(:disabled)").prop("checked", false);
        });
    }

    this.getNationsInCommunity = function (communityId) {
        /// <summary>Gets the nation rows that are connected to a community.</summary>
        /// <param name="communityId" type="Number">ID of the community to find nations of.</param>
        /// <returns type="Array">Array of jQuery objects; each object is a nation row.</returns>

        var nationRows = $(m_editor).find(NATION_TABLE_SELECTOR).find("tr").filter(function (index) {
            return FilterNationsByCommunityId(this, communityId);
        });
        return nationRows;
    }

    function FilterNationsByCommunityId(nation, communityId) {
        /// <summary>Filters a list of nation rows, depending on whether are part of the community provided.</summary>
        /// <param name="nation" type="object">Nation row to determine whether should be filtered.</param>
        /// <returns type="Array">Array of jQuery objects; each object is a nation row.</returns>

        var includeNation = false;
        var ids = $(nation).attr(COMMUNITY_ID_SELECTOR);
        if (ids) {
            var json = JSON.parse(ids);
            includeNation = json.indexOf(communityId) > -1;
        }
        return includeNation;
    }

    function NationIsSelectedByCommunity(nation) {
        /// <summary>Return a boolean value as to whether a nation is currently selected by a community within the view.</summary>
        /// <param name="nation" type="object">Nation row to determine whether is being selected by a community.</param>
        /// <returns type="Boolean">Value indicating whether the nation is currently selected by a community within the view.</summary>

        var selectedCommunities = $(m_editor).find(COMMUNITY_TABLE_SELECTOR + " :checkbox").filter(function (index) {
            var selectNation = false;
            if (this.checked) {
                var communityId = $(this).data("id");
                var ids = JSON.parse($(nation).attr(COMMUNITY_ID_SELECTOR));
                selectNation =  ids.indexOf(communityId) > -1;
            }
            return selectNation;
        });
        return selectedCommunities.length > 0;
    }
}

ReleasabilityMembersEditor.initialise = function (container) {
    /// <summary>Initialises all ReleasabilityMembersViewModel editors on the page.</summary>
    /// <param name="container" type="Object">jQuery object of the editor container.</param>
    /// <returns type="Object">The created editor JS object.</returns>

    var editorJsInstance = new ReleasabilityMembersEditor(container);
    editorJsInstance.initialiseEditor();

    return editorJsInstance;
}
