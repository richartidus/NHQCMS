'use strict';
/**
 * @function SearchTypeAheadEditor - Sets up the search box to return the results of the search.
 * @param {object} editorSelector - The editor selector.
 * @param {string} url - The url of the controller action to post the search terms to.
 * @param {object} customOptions - Optional custom options for autocomplete.
 */
function SearchTypeAheadEditor(editorSelector, url, customOptions) {

    var _editor = $(editorSelector);

    var _url = url;

    var _value = $(editorSelector + "_Id");

    /**
     * @function _autoCompleteRetrieveAction - Provides the search results to the user.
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

    /**
     * @default - Default options for autocomplete.
     */
    SearchTypeAheadEditor.defaults = {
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
        },
        placeholder: "Search..."
    };

    var _options = $.extend({}, SearchTypeAheadEditor.defaults, customOptions);
    _editor.autocomplete(_options);
    _editor.attr("placeholder", _options.placeholder);
}

/**
 * @function SearchTypeAheadEditor.Initialise - Initialises the input field provided.
 * @param {object} editorSelector - The editor selector.
 * @param {string} url - The url of the controller method to post the search terms to.
 * @param {object} customOptions - Optional custom options for autocomplete.
 */
SearchTypeAheadEditor.initialise = function (editorSelector, url, customOptions) {

    var editorJsInstance = new SearchTypeAheadEditor(editorSelector, url, customOptions);
    return editorJsInstance;
}