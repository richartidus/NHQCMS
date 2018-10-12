'use strict';
/**
 * Sets up the search box to return the sreuslts of the search
 * @param {object} editorSelector - The editor selector.
 * @param {string} url - The url of the controller action to post the search terms to.
 */
function SearchTypeAheadEditor(editorSelector, url) {

    /** _editor - The editor selector. */
    var _editor = $(editorSelector);

    /** _url - The url to provide the search terms to. */
    var _url = url;

    /** _value - The value to set when getting the selecting an item from the search results. */
    var _value = $(editorSelector + "_Id");

    /**
     * Provides the search results to the user.
     * @param {string} request - The search terms.
     * @param {JSON} response - The results of the search.
     */
    var _autoCompleteRetrieveAction = function (request, response) {

        var _userSearchSuccess = function (data) {

            var autocompleteData = $.map(data, function (user) {
                return { label: user.name, value: user.id };
            });
            response(autocompleteData);
        };
        $.ajax({
            method: "POST",
            contentType: "application/json",
            url: _url,
            data: JSON.stringify({
                searchText: request.term
            })
        }).done(_userSearchSuccess);
    };
    _editor.autocomplete(
        {
            minLength: 1,
            delay: 200,
            source: _autoCompleteRetrieveAction,
            select: function (event, ui) {
                event.preventDefault();
                _value.val(ui.item.value);
                _editor.val(ui.item.label);
            },
            focus: function (event, ui) {
                event.preventDefault();
                _value.val(ui.item.value);
                _editor.val(ui.item.label);
            }
        });
}

/**
 * Initialises the input field provided.
 * @param {object} editorSelector - The editor selector.
 * @param {string} url - The url of the controller method to post the search terms to.
 */
SearchTypeAheadEditor.initialise = function (editorSelector, url) {

    var editorJsInstance = new SearchTypeAheadEditor(editorSelector, url);
    return editorJsInstance;
}