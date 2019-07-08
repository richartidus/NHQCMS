var getAllListItemLinks, getDataValueFromActiveItemInList, setPanelBodyContent, setListItemActive, setPanelHeaderVariable,
    togglePanelHeaderText, setPanelListVisibility, setPanelActive, getDataValueFromObject, setPanelBodyVisibility,
    removeActiveFromListItems, urlHelpers;

var documentGeneration = function () {

    /// <field name="inputs" type="Object">The inputs that are shown within the Meeting Association view.</field>
    var inputs;

    /// <field name="options" type="Object">The options that allow document generation.</field>
    var options;

    return {
        init: function () {
            /// <summary>Operations used on initialization.</summary>

            inputs = documentGeneration.options.inputs;
            options = documentGeneration.options;

            getAllListItemLinks(inputs.groupPanelElement).bind("click", function (event) {
                event.preventDefault();
                documentGeneration.onGroupSelection($(this));
            });

            documentGeneration.bindDocumentTypeEventHandler();

            documentGeneration.bindNhqDocumentTypeEventHandler();

            inputs.groupChangeButton.click(documentGeneration.onGroupChangeButton);

            inputs.selectMeetingDocumentButton.click(documentGeneration.onSelectMeetingDocumentButton);

            inputs.selectNhqDocumentButton.click(documentGeneration.onSelectNhqDocumentButton);

            inputs.documentTypeChangeButton.click(documentGeneration.onDocumentTypeChangeButton);

            inputs.nhqDocumentTypeChangeButton.click(documentGeneration.onNhqDocumentTypeChangeButton);
        },

        updateSidebar: function (groupId) {
            /// <summary>Replaces the side bar with the response from the server.</summary>
            /// <param name="groupId" type="Number">Id of the group the side bar is for or null/undefined for no group.</param>

            $(".left-nav").empty();

            $.ajax(options.sideBarUrl,
                {
                    data: { GroupId: groupId },
                    method: "POST",
                    contentType: "application/x-www-form-urlencoded"
                })
                .done(function (response) {
                    $(".left-nav").html(response);
                });
        },

        loadDocumentDetailsPartial: function () {
            /// <summary>Loads the form to create a new document for the selected group / type.</summary>
            var groupId = (getDataValueFromActiveItemInList(inputs.groupPanelElement.children(".list-group"), "groupid") == undefined)
                ? inputs.defaultGroupId
                : getDataValueFromActiveItemInList(inputs.groupPanelElement.children(".list-group"), "groupid");

            var documentTypeId = (getDataValueFromActiveItemInList(inputs.documentTypePanelElement.children(".list-group"), "documenttypeid") == undefined)
                ? getDataValueFromActiveItemInList(inputs.nhqDocumentTypePanelElement.children(".list-group"), "documenttypeid")
                : getDataValueFromActiveItemInList(inputs.documentTypePanelElement.children(".list-group"), "documenttypeid");


            $.post(options.newDocumentUrl,
                {
                    GroupId: groupId,
                    DocumentTypeId: documentTypeId
                })
                .done(function (response) {
                    setPanelBodyContent(inputs.documentDetailsPanelElement, response);
                });
        },

        onGroupSelection: function (selectedGroupElement) {
            /// <summary>Event handler for when a group is selected.</summary>
            /// <param name="selectedGroupElement" type="Object">jQuery object of the element that was clicked.</param>

            setListItemActive(selectedGroupElement);

            setPanelHeaderVariable(inputs.groupPanelElement, selectedGroupElement.text());
            togglePanelHeaderText(inputs.groupPanelElement, false);
            setPanelListVisibility(inputs.groupPanelElement, false);
            setPanelActive(inputs.groupPanelElement, false);

            documentGeneration.updateSidebar(getDataValueFromObject(selectedGroupElement, "groupid"));

            setPanelActive(inputs.documentTypePanelElement, true);
            documentGeneration.setupDocumentTypePanelForGroup($(selectedGroupElement).data("groupid"));
            setPanelBodyVisibility(inputs.documentTypePanelElement, false);
            setPanelListVisibility(inputs.documentTypePanelElement, true);
        },

        onDocumentTypeSelection: function (selectedTypeElement) {
            /// <summary>Event handler for when a type is selected.</summary>
            /// <param name="selectedTypeElement" type="Object">jQuery object of the element that was clicked.</param>

            setListItemActive(selectedTypeElement);

            setPanelHeaderVariable(inputs.documentTypePanelElement, selectedTypeElement.text());
            togglePanelHeaderText(inputs.documentTypePanelElement, false);
            setPanelListVisibility(inputs.documentTypePanelElement, false);
            setPanelActive(inputs.documentTypePanelElement, false);

            setPanelActive(inputs.documentDetailsPanelElement, true);
            setPanelBodyContent(inputs.documentDetailsPanelElement, "Loading...");

            documentGeneration.loadDocumentDetailsPartial();
        },

        onNhqDocumentTypeSelection: function (selectedTypeElement) {
            /// <summary>Event handler for when a type is selected.</summary>
            /// <param name="selectedTypeElement" type="Object">jQuery object of the element that was clicked.</param>

            setListItemActive(selectedTypeElement);

            setPanelHeaderVariable(inputs.nhqDocumentTypePanelElement, selectedTypeElement.text());
            togglePanelHeaderText(inputs.nhqDocumentTypePanelElement, false);
            setPanelListVisibility(inputs.nhqDocumentTypePanelElement, false);
            setPanelActive(inputs.nhqDocumentTypePanelElement, false);

            setPanelActive(inputs.documentDetailsPanelElement, true);
            setPanelBodyContent(inputs.documentDetailsPanelElement, "Loading...");

            documentGeneration.loadDocumentDetailsPartial();
        },

        setupDocumentTypePanelForGroup: function (groupId) {
            /// <summary>Sets up the document type selection panel for supplied group.</summary>
            /// <param name="groupId" type="Number">The Id of the group to retrieve document types for.</param>

            $(inputs.documentTypePanelElement.children(".list-group")).empty();

            $.ajax({
                data: JSON.stringify({ "id": groupId }),
                method: "POST",
                url: options.documentTypesUrl,
                contentType: "application/json"
            }).done(setDocumentTypePanel)
            .fail(
                function () {
                    setPanelBodyContent(inputs.documentTypePanelElement, "Error retrieving supported document types for the group.  Please try again.  If the problem persists contact support.");
                    setPanelBodyVisibility(inputs.documentTypePanelElement, true);
                    setPanelListVisibility(inputs.documentTypePanelElement, false);
                }
            );

            function setDocumentTypePanel(data) {
                /// <summary>Set the content for the Document Type panel.</summary>
                /// <param name="data" type="Object">The data to populate the panel with.</summary>

                if (data.length > 0) {
                    setPanelBodyVisibility(inputs.documentTypePanelElement, false);
                    setPanelListVisibility(inputs.documentTypePanelElement, true);
                    $(inputs.documentTypePanelElement.children(".list-group"))
                        .empty();
                    for (var i = 0; i < data.length; i += 1) {
                        $(inputs.documentTypePanelElement.children(".list-group"))
                            .append($("<a>", {
                                href: "#",
                                "class": "list-group-item",
                                "data-documenttypeid": data[i].id,
                                text: data[i].typeName
                            }));
                    }

                    documentGeneration.bindDocumentTypeEventHandler();
                    documentGeneration.selectDocumentTypeFromUrl();
                } else {
                    setPanelBodyVisibility(inputs.documentTypePanelElement, true);
                    setPanelListVisibility(inputs.documentTypePanelElement, false);
                    setPanelBodyContent(inputs.documentTypePanelElement, "No supported document types for group");
                }
            }
        },

        bindDocumentTypeEventHandler: function () {
            /// <summary>Binds the Document Type event handler.</summary>

            getAllListItemLinks(inputs.documentTypePanelElement).bind("click", function (event) {
                event.preventDefault();
                documentGeneration.onDocumentTypeSelection($(this));
            });
        },

        bindNhqDocumentTypeEventHandler: function () {
            /// <summary>Binds the NHQ Document Type event handler.</summary>

            getAllListItemLinks(inputs.nhqDocumentTypePanelElement).bind("click", function (event) {
                event.preventDefault();
                documentGeneration.onNhqDocumentTypeSelection($(this));
            });
        },

        onGroupChangeButton: function () {
            /// <summary>Event handler for the Group Change button.</summary>

            togglePanelHeaderText(inputs.groupPanelElement, true);
            removeActiveFromListItems(inputs.groupPanelElement);
            setPanelListVisibility(inputs.groupPanelElement, true);
            setPanelActive(inputs.groupPanelElement, true);

            togglePanelHeaderText(inputs.documentTypePanelElement, true);
            removeActiveFromListItems(inputs.documentTypePanelElement);
            setPanelListVisibility(inputs.documentTypePanelElement, false);
            setPanelActive(inputs.documentTypePanelElement, false);
            setPanelBodyVisibility(inputs.documentTypePanelElement, true);
            setPanelBodyContent(inputs.documentTypePanelElement, "Select a Group first.");

            setPanelActive(inputs.documentDetailsPanelElement, false);
            setPanelBodyContent(inputs.documentDetailsPanelElement, "Select a Document Type first.");

            documentGeneration.updateSidebar();
        },

        onSelectMeetingDocumentButton: function () {
            /// <summary>Event handler for the Create Meeting Document button.</summary>

            documentGeneration.initialisePanels();

            updateDocumentDetailsStepNumber(4);

            setPanelActive(inputs.groupPanelElement, true);
            setPanelActive(inputs.nhqDocumentTypePanelElement, false);

            setPanelVisibility(inputs.groupPanelElement, true);
            setPanelVisibility(inputs.documentTypePanelElement, true);
            setPanelVisibility(inputs.nhqDocumentTypePanelElement, false);
        },

        onSelectNhqDocumentButton: function () {
            /// <summary>Event handler for the Create NATO Document button.</summary>

            documentGeneration.initialisePanels();

            updateDocumentDetailsStepNumber(3);

            setPanelActive(inputs.groupPanelElement, false);
            setPanelActive(inputs.nhqDocumentTypePanelElement, true);

            setPanelVisibility(inputs.groupPanelElement, false);
            setPanelVisibility(inputs.documentTypePanelElement, false);
            setPanelVisibility(inputs.nhqDocumentTypePanelElement, true);
        },

        onDocumentTypeChangeButton: function () {
            /// <summary>Event handler for the Document Type Change button.</summary>

            togglePanelHeaderText(inputs.documentTypePanelElement, true);
            removeActiveFromListItems(inputs.documentTypePanelElement);
            setPanelListVisibility(inputs.documentTypePanelElement, true);
            setPanelActive(inputs.documentTypePanelElement, true);

            setPanelActive(inputs.documentDetailsPanelElement, false);
            setPanelBodyContent(inputs.documentDetailsPanelElement, "Select a Document Type first.");
        },

        onNhqDocumentTypeChangeButton: function () {
            /// <summary>Event handler for the NHQ Document Type Change button.</summary>

            togglePanelHeaderText(inputs.nhqDocumentTypePanelElement, true);
            removeActiveFromListItems(inputs.nhqDocumentTypePanelElement);
            setPanelListVisibility(inputs.nhqDocumentTypePanelElement, true);
            setPanelActive(inputs.nhqDocumentTypePanelElement, true);

            setPanelActive(inputs.documentDetailsPanelElement, false);
            setPanelBodyContent(inputs.documentDetailsPanelElement, "Select a Document Type first.");
        },

        oneGroupCheck: function () {
            /// <summary>Checks if there is only one available group, and if there is selects it.</summary>
            /// <returns type="Boolean">True if there was only one group and it was selected, false otherwise.</returns>

            var initialGroupLinks = getAllListItemLinks(inputs.groupPanelElement);
            if (initialGroupLinks.length === 1) {
                documentGeneration.onGroupSelection(initialGroupLinks);
                return true;
            }

            return false;
        },

        selectGroupFromUrl: function () {
            /// <summary>Attempts to set the initial group via any URL hash parameters.</summary>

            var initialGroupId = urlHelpers.getUrlHashValueForKey("group");
            if (urlHelpers.getUrlHashValueForKey("group") !== undefined) {
                var groupListItem = $(document).find('[data-groupid="' + initialGroupId + '"]');
                documentGeneration.onGroupSelection(groupListItem);
            }
        },

        selectDocumentTypeFromUrl: function () {
            /// <summary>Attempts to set the initial document type via any URL hash parameters.</summary>

            //Should only select from URL if this is the initial load.
            if (options.initialDocumentTypeSelection) {
                var initialDocumentTypeId = urlHelpers.getUrlHashValueForKey("initialDocumentType");
                if (initialDocumentTypeId !== undefined) {
                    var documentTypeListItem = $(document).find('[data-documenttypeid="' + initialDocumentTypeId + '"]');
                    documentGeneration.onDocumentTypeSelection(documentTypeListItem);
                }
                options.initialDocumentTypeSelection = false;
            }
        },

        initialisePanels: function () {
            togglePanelHeaderText(inputs.groupPanelElement, true);
            removeActiveFromListItems(inputs.groupPanelElement);
            setPanelListVisibility(inputs.groupPanelElement, true);

            togglePanelHeaderText(inputs.documentTypePanelElement, true);
            removeActiveFromListItems(inputs.documentTypePanelElement);
            setPanelListVisibility(inputs.documentTypePanelElement, false);
            setPanelActive(inputs.documentTypePanelElement, false);
            setPanelBodyVisibility(inputs.documentTypePanelElement, true);
            setPanelBodyContent(inputs.documentTypePanelElement, "Select a Group first.");

            togglePanelHeaderText(inputs.nhqDocumentTypePanelElement, true);
            setPanelListVisibility(inputs.nhqDocumentTypePanelElement, true);
            removeActiveFromListItems(inputs.nhqDocumentTypePanelElement);

            setPanelActive(inputs.documentDetailsPanelElement, false);
            setPanelBodyContent(inputs.documentDetailsPanelElement, "Select a Document Type first.");

            documentGeneration.updateSidebar();
        }
    };
}();
