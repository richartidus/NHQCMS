var inputHelpers;

'use strict';
function PeoplePickerEditor(editor, autoCompleteUrl, newRowUrl) {
	/// <summary>Functions needed for the PeoplePickerViewModel editors.</summary>
    /// <param name="editor">The editor to enabled JavaScript on.</param>
    /// <param name="autoCompleteUrl" type="String">URL to get auto-complete suggestions from.</param>
    /// <param name="newRowUrl" type="String">URL to get new row HTML from.</param>

	/// <field name="_self" type="Object">Reference to this object for use in event callbacks.</field>
	var _self = this;

	/// <field name="_editor" type="Object">jQuery object of the editor.</field>
	var _editor = editor;

    /// <field name="_autoCompleteUrl" type="String">URL to get auto-complete suggestions from.</field>
	var _autoCompleteUrl = autoCompleteUrl;

    /// <field name="_newRowUrl" type="String">URL to get new row HTML from.</field>
    var _newRowUrl = newRowUrl;

    /// <field name="_searchCache" type="Object">
    /// Object containing completed auto-complete lookups. Used to speed up requests that have already been performed.
	/// </field>
    var _searchCache = {};

    this.initialiseEditor = function () {
		/// <summary>Initialises initial values and adds event handlers.</summary>

        this.validateParameters();
		this.addEventHandlers();
		this.initialiseAutoComplete();
	}

    this.validateParameters = function () {
        /// <summary>Ensures values have been passed to the constructor of the object.</summary>

        if (_editor === null) {
            throw 'editor is required.';
        }

        if (_autoCompleteUrl === '') {
            throw 'autoCompleteUrl is required.';
        }

        if (_newRowUrl === '') {
            throw 'newRowUrl is required.';
        }
    }

	this.addEventHandlers = function () {
		/// <summary>Attaches event handlers to the editor.</summary>

	    _editor.on('click', '.remove-user', this.onRemoveUserButtonClick);
	}

	this.initialiseAutoComplete = function () {
		/// <summary>Initialises the auto-complete functionality on the search input.</summary>

	    var searchInput = _editor.find('.search-input');
	    var searchInputParent = searchInput.parent();

		searchInput.autocomplete({
            autoFocus: true,
	        minLength: 2,
	        source: this.searchAutoCompleteSource,
	        select: this.searchAutoCompleteSelect,
	        focus: this.searchAutoCompleteFocus,
	        appendTo: searchInputParent
	    });
	}

	this.searchAutoCompleteFocus = function (event) {
	    /// <summary>Event handler for when a auto-complete result is highlighted.</summary>
	    /// <param name="event">jQuery UI auto-complete event that triggered this handler.</param>

	    // Override jQuery UI's auto-complete default event handling.
        event.preventDefault();

        // Ensure none of the other options have the "Add" text.
        $('.add-label').remove();

        // Append the word "Add" to the right of the focused option.
        var focusedListItem = $(event.currentTarget).find('.ui-state-active');
        focusedListItem.append($('<span/>').addClass('add-label pull-right').html('Add'));
    }

    this.searchAutoCompleteSelect = function(event, ui) {
        /// <summary>Event handler for when a auto-complete result is selected (clicked).</summary>
        /// <param name="event">jQuery UI auto-complete event that triggered this handler.</param>
        /// <param name="ui">jQuery UI auto-complete object containing state of the auto-complete field.</param>

        // Override jQuery UI's auto-complete default event handling.
        event.preventDefault();

        // Clear the current search since a user has been selected.
        var searchInput = _editor.find('.search-input');
        searchInput.val('');

        // Disable the form the editor is in while the user row is being retrieved from the user.
        inputHelpers.disableForm(_editor.closest('form'));

        // Send request to the server to get the row to add to the people picker table.
        $.ajax({
            method: 'GET',
            url: _newRowUrl,
            data: { id: ui.item.value }
        }).success(function (response) {
            // Got row to add to people picker. Remove any no users messages since there is now at least one user.
            _editor.find('.no-users').remove();

            // Append the row from the server to the people picker table.
            _editor.find('.people-picker-table-body').append(response);

            // Re-enable the form and place cursor back in the search input.
            inputHelpers.enableForm(_editor.closest('form'));
            searchInput.focus();
        });
    }

    this.searchAutoCompleteSource = function (request, response) {
        /// <summary>Source for getting user name auto-complete data.</summary>
        /// <param name="request">jQuery UI auto-complete request.</param>
        /// <param name="response">jQuery UI auto-complete callback.</param>

	    var onQuerySuccess = function (queryResponse) {
	        /// <summary>Event handler for when the auto-complete query is completed successfully.</summary>
	        /// <param name="queryResponse">Response for the server's search end-point.</param>

            // Create array to hold responses parsed into a jQuery UI auto-complete object.
	        var autoCompleteData = [];

            // Parse and add each returned user to the auto-complete object.
	        for (var i = 0; i < queryResponse.length; i++) {
	            autoCompleteData.push({ value: queryResponse[i].Id, label: queryResponse[i].DisplayName });
	        }

            // Cache the auto-complete object in case the same query is made again later.
	        _searchCache[request.term] = autoCompleteData;

            // Remove already selected users from suggestions.
	        var filteredAutoCompleteData = _self.searchAutoCompleteRemoveSelectedUsers(autoCompleteData);

            // Pass the filtered auto-complete object to jQuery UI's callback.
	        response(filteredAutoCompleteData);
		}

	    if (request.term in _searchCache) {
	        // If request has already been made and cached use cached version.
	        var cachedAutoCompleteData = _searchCache[request.term];

	        // Remove already selected users from suggestions.
	        var filteredAutoCompleteData = _self.searchAutoCompleteRemoveSelectedUsers(cachedAutoCompleteData);

	        // Pass the filtered auto-complete object to jQuery UI's callback.
	        response(filteredAutoCompleteData);
	    } else {
            // Request is not cached, query the server for users.
            $.ajax({
                method: 'GET',
                content: 'application/json',
                url: _autoCompleteUrl,
                data: { 'searchTerm': request.term }
            }).success(onQuerySuccess);
        }
    }

    this.searchAutoCompleteRemoveSelectedUsers = function (autoCompleteData) {
        /// <summary>Removes selected users from unfiltered suggestions.</summary>
        /// <param name="autoCompleteData">Unfiltered auto complete data.</param>

        // Get the IDs of users that have been selected so they can be removed from the suggestions later.
        var selectedUserIds = this.getSelectedUserIds();

        // Copy the auto-complete data to a new array to be filtered within.
        var filteredAutoCompleteData = autoCompleteData.filter(function (autoCompleteItem) {
            return selectedUserIds.indexOf(autoCompleteItem.value) === -1;
        });

        return filteredAutoCompleteData;
    }

    this.getSelectedUserIds = function () {
        /// <summary>Gets an array of IDs of users that have been selected within the people picker.</summary>

        // Create an array to hold the ID values of users that have already been selected.
        var selectedUserIds = [];

        // Find the hidden inputs that contain the IDs of selected users, and add them to the array.
        _editor.find('.user-row-id').each(function (index, element) {
            selectedUserIds.push(inputHelpers.getValueAsInt($(element)));
        });

        return selectedUserIds;
    }

	this.onRemoveUserButtonClick = function () {
	    /// <summary>Event handler for when the Remove button is clicked.</summary>

        // Remove the user from the table.
        $(this).closest('.user-row').remove();

        // Check if there any users left in the table. Add a message if there are none.
        var tableBody = _editor.find('.people-picker-table-body');
        if (tableBody.children().length === 0) {
            tableBody.append('<tr class="no-users"><td colspan="2">No users selected.</td></tr>');
        }
    }
}

PeoplePickerEditor.initialise = function (container, autoCompleteUrl, newRowUrl) {
	/// <summary>Initialises a PeoplePickerEditor editor.</summary>
    /// <param name="container" type="Object">jQuery object of the editor container.</param>
    /// <param name="autoCompleteUrl" type="String">URL to get auto-complete suggestions from.</param>
    /// <param name="newRowUrl" type="String">URL to get new row HTML from.</param>
	/// <returns type="Object">The created editor JS object.</returns>

	var editorJsInstance = new PeoplePickerEditor(container, autoCompleteUrl, newRowUrl);
	editorJsInstance.initialiseEditor();

	return editorJsInstance;
}
