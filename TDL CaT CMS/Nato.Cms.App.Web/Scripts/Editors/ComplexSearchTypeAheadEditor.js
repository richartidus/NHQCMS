'use strict';
/**
 * @function ComplexSearchTypeAheadEditor - Sets up the search box to return the results of the search.
 * @param {object} editorSelector - The editor selector.
 * @param {string} url - The url of the controller action to post the search terms to.
 * @param {object} customOptions - Optional custom options for autocomplete.
 */
function ComplexSearchTypeAheadEditor(editorSelector, url, params, customOptions) {

    var _editor = $(editorSelector);

    var _url = url;

    var _params = params;

    var _value = $(editorSelector + "_Id");

    /**
     * @function _autoCompleteRetrieveAction - Provides the search results to the user.
     * @param {string} request - The search terms.
     * @param {JSON} response - The results of the search.
     */
    var _autoCompleteRetrieveAction = function (request, response) {

        var _userSearchSuccess = function (data) {

            var autocompleteData;

            if (data.length < 1) {
                data = [{ "id": 1, "name": "Your query returned no results" }];
            }

            autocompleteData = $.map(data, function (o) {
                return { label: o.name, value: o.id };
            });

            $('.ui-autocomplete').click(onAutoCompleteSelectionChanged);
            $('.ui-autocomplete-input').click(onAutoCompleteSelectionStarted);

            response(autocompleteData);
        };

        var payload = {};

        $.each(_params, function (i, o) {

            if (typeof (o) === 'object') {
                payload[Object.keys(o)] = $('#' + o[Object.keys(o)]).val();
            } else {
                payload[o] = $('#' + o).val()
            }
        });

        payload.Query = request.term

        $.ajax({
            method: "POST",
            contentType: "application/json",
            url: _url,
            data: JSON.stringify(payload)
        }).done(_userSearchSuccess);
    };

    /**
     * @default - Default options for autocomplete.
     */
    ComplexSearchTypeAheadEditor.defaults = {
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

    var _options = $.extend({}, ComplexSearchTypeAheadEditor.defaults, customOptions);
    _editor.autocomplete(_options);
    _editor.attr("placeholder", _options.placeholder);
}

/**
 * @function ComplexSearchTypeAheadEditor.Initialise - Initialises the input field provided.
 * @param {object} editorSelector - The editor selector.
 * @param {string} url - The url of the controller method to post the search terms to.
 * @param {object} customOptions - Optional custom options for autocomplete.
 */
ComplexSearchTypeAheadEditor.initialise = function (editorSelector, url, params, customOptions) {

    var editorJsInstance = new ComplexSearchTypeAheadEditor(editorSelector, url, params, customOptions);
    return editorJsInstance;
}
