'use strict';
function SearchTypeAheadEditor(editorSelector, url) {
    ///<summary>Sets up the search box to return the results of the search</summary>

    /// <field name="_editor" type="Object">jQuery object of the editor.</field>
    var _editor = $(editorSelector);

    /// <field name="_url" type="String">The url to provide the search terms to.</field>
    var _url = url;

    /// <field name="_value" type="Integer">Stores the value of the search result.</field>
    var _value = $(editorSelector + "_Id");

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

SearchTypeAheadEditor.initialise = function (editorSelector, url) {
    /// Initialises the input field provided.
    /// <param name="editor">The Id of the input field to provide search results to.</param>
    /// <param name="url">The url to provide the search terms to.</param>
    /// <returns type="Object">The created editor JS object.</returns>

    var editorJsInstance = new SearchTypeAheadEditor(editorSelector, url);
    return editorJsInstance;
}