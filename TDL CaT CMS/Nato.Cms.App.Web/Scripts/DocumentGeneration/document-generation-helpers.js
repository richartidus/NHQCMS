function setPanelBodyContent(panel, content) {
    /// <summary>Updates the content of a panel-body with the passed content.</summary>
    /// <param name="panel" type="Object">jQuery object of the panel containing the panel-body to update.</param>
    /// <param name="content" type="String">Content to replace the panel-body with.</param>

    var panelBody = panel.children(".panel-body");
    panelBody.html(content);
}

function setPanelVisibility(panel, visible) {
    /// <summary>Changes the visibility of a panel.</summary>
    /// <param name="panel" type="Object">jQuery object of the panel containing the list-group to show/hide.</param>
    /// <param name="visible" type="Boolean">True to show the list, false to hide.</param>

    setElementVisibility(panel, visible);
}

function setPanelListVisibility(panel, visible) {
    /// <summary>Changes the visibility of .list-group within a panel.</summary>
    /// <param name="panel" type="Object">jQuery object of the panel containing the list-group to show/hide.</param>
    /// <param name="visible" type="Boolean">True to show the list, false to hide.</param>

    var panelListElement = panel.children(".list-group");
    setElementVisibility(panelListElement, visible);
}

function setPanelHeaderVariable(panel, newContent) {
    /// <summary>Changes the content of any .header-variable within the passed panel.</summary>
    /// <param name="panel" type="Object">jQuery object of the panel containing the header-variable to change.</param>
    /// <param name="newContent" type="String">The text to use in the header-variable.</param>

    var headerVariableElements = $(panel).find(".header-variable");
    headerVariableElements.text(newContent);
}

function setPanelBodyVisibility(panel, visible) {
    /// <summary>Changes the visibility of .panel-body within a panel.</summary>
    /// <param name="panel" type="Object">jQuery object of the panel containing the panel-body to show/hide.</param>
    /// <param name="visible" type="Boolean">True to show the panel-body, false to hide.</param>

    var panelBodyElement = panel.children(".panel-body");
    setElementVisibility(panelBodyElement, visible);
}

function setPanelActive(panel, activate) {
    /// <summary>Updates CSS classes on a panel to make the panel appear active.</summary>
    /// <param name="panel" type="Object">jQuery object of the panel to change the style of.</param>
    /// <param name="activate" type="Boolean">True to add the active styling, false to remove.</param>

    if (activate) {
        panel.removeClass("panel-default").addClass("panel-primary");
    } else {
        panel.removeClass("panel-primary").addClass("panel-default");
    }
}

function setListItemActive(listItem) {
    /// <summary>Adds the active class to the passed list item.</summary>
    /// <param name="listItem" type="Object">jQuery object of the list item to make active.</param>

    listItem.addClass("active");
}

function removeActiveFromListItems(panel) {
    /// <summary>Removes the active class from all list items.</summary>
    /// <param name="panel" type="Object">jQuery object of the panel containing the list.</param>

    var panelListElement = panel.children(".list-group");
    panelListElement.children(".active").removeClass("active");
}

function getDataValueFromActiveItemInList(listElement, dataVariable) {
    /// <summary>Gets the data value for the active item in a list.</summary>
    /// <param name="listElement" type="Object">jQuery object of the list to find the active element in.</param>
    /// <param name="dataVariable" type="String">Name of the data variable holding the required data.</param>
    /// <returns type="String">Value of the data variable in the active item.</returns>

    var activeItem = listElement.children(".active");
    return activeItem.data(dataVariable);
}

function getDataValueFromObject(object, dataVariable) {
    /// <summary>Gets the data value for the passed object.</summary>
    /// <param name="object" type="Object">jQuery object to get the data from.</param>
    /// <param name="dataVariable" type="String">Name of the data variable holding the required data.</param>
    /// <returns type="String">Value of the data variable for the object.</returns>

    return object.data(dataVariable);
}

function togglePanelHeaderText(panel, selected) {
    /// <summary>Toggles the show and hide classed on elements in a panel-heading.</summary>
    /// <param name="panel" type="Object">jQuery object of the panel containing the headings to toggle.</param>

    var selectHeading = $(panel).find(".panel-heading > .heading-select");
    var selectedHeading = $(panel).find(".panel-heading > .heading-selected");

    if (selected) {
        selectHeading.removeClass("hide").addClass("show");
        selectedHeading.removeClass("show").addClass("hide");
    } else {
        selectHeading.addClass("hide").removeClass("show");
        selectedHeading.addClass("show").removeClass("hide");
    }
}

function setElementVisibility(element, visible) {
    /// <summary>Changes an elements visibility by adding/removing Bootstrap CSS classes.</summary>
    /// <param name="element" type="Object">jQuery object of the element to show/hide.</param>
    /// <param name="visible" type="Boolean">True to show the element, false to hide.</param>

    if (visible) {
        element.removeClass("hide").addClass("show");
    } else {
        element.removeClass("show").addClass("hide");
    }
}

function getAllListItemLinks(panel) {
    /// <summary>Gets all a elements in a list-group within a panel.</summary>
    /// <param name="panel" type="Object">jQuery object of the panel to get linked list items from.</param>
    /// <returns type="Object">jQuery object containing all a elements in the panels list-group.</returns>

    return panel.children(".list-group").children("a");
}

function updateDocumentDetailsStepNumber(stepNumber) {
    /// <summary>Updates the step number of the document details panel.</summary>
    /// <param name="stepNumber" type="number">The step number to update to.</param>

    $("#documentDetails-panel #step-number").html(stepNumber);
}