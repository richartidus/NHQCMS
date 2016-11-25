var paperAssociation = function () {

    /// <field name="inputs" type="Object">Inputs provided by the caller.</field>
    var inputs;

    /// <field name="options" type="Object">Options provided by the caller.</field>
    var options;

    /// <field name="documentNumberSet" type="Boolean">Boolean indicating whether the document number has been set.</field>
    var documentNumberSet = false;

    return {
        init: function () {
            /// <summary>Initialization method for the page.</summary>

            options = paperAssociation.options;
            inputs = paperAssociation.options.inputs;

            inputs.documentNumberInputs = [inputs.titleInput, inputs.meetingInput]
            $(inputs.titleInput).focus();
            paperAssociation.bindEventHandlers();
            paperAssociation.updatePrefix();
        },

        bindEventHandlers: function () {
            /// <summary>Bind the event handlers for the form.</summary>

            inputs.releasabilityInput.change(paperAssociation.onReleasabilityChange);

            $(inputs.titleInput).bind("propertychange change click keyup input paste", function () {
                paperAssociation.updateTitle();
            });

            $(inputs.meetingInput).bind("change", function () {
                paperAssociation.updatePrefix();
            });
        },

        onReleasabilityChange: function () {
            /// <summary>Shows/hides Originators Choice selection depending on selected releasability.</summary>

            var selectedReleasabilityId = inputHelpers.getValueAsInt($(this));

            if (selectedReleasabilityId === inputs.originatorsChoiceReleasability) {
                inputHelpers.showInput(inputs.originatorsChoiceInput, false);
                $(inputs.originatorsChoiceModal).modal("show");
            } else {
                inputHelpers.hideInput(inputs.originatorsChoiceInput);
            }
        },

        canCheckForDocumentNumber: function () {
            /// <summary>Returns a boolean value as to whether the conditions have been met to request a new document number.</summary>
            /// <returns type="Boolean">Value as to whether the conditions have been met to request a new document number.</returns>

            var canCheck = inputs.documentNumberInputs.every(function (input) {
                return input.val() !== "";
            });

            if (canCheck == false) {
                documentNumberSet = false;
            }

            return canCheck;
        },

        getDocumentPrefix: function () {
            /// <summary>Retrieve and append the document prefix.</summary>

            documentNumberSet = true;
            inputs.documentNumberTitleSpan.text("Loading...");
            inputs.documentPrefixSpan.empty();

            var jsonData = {
                MeetingId: inputs.meetingInput.val(),
                PaperDocumentTypeId: inputs.paperDocumentTypeId
            }

            $.ajax(options.paperNumberUrl,
                {
                    data: JSON.stringify(jsonData),
                    contentType: "application/json",
                    method: "POST"
                })
            .done(function (response) {
                if (response.Success === true) {
                    inputs.documentPrefixSpan.text(response.Values);
                    paperAssociation.appendDocumentTitle();
                }
            })
            .fail(function () {
                documentNumberSet = false;
                inputs.documentNumberTitleSpan.text("Error Loading Document Number");
            });
        },

        updatePrefix: function () {
            /// <summary>Update the prefix for the document number, if appropriate.</summary>

            if(paperAssociation.canCheckForDocumentNumber()){
                paperAssociation.getDocumentPrefix();
            } else {
                inputs.documentPrefixSpan.empty();
                inputs.documentNumberTitleSpan.empty();
            }
        },

        updateTitle: function () {
            /// <summary>Update the document number title element.</summary>

            if (paperAssociation.canCheckForDocumentNumber()) {
                if ($(inputs.documentPrefixSpan).text() === '') {
                    if (documentNumberSet == false)
                    {
                        paperAssociation.getDocumentPrefix();
                    }
                } else {
                    paperAssociation.appendDocumentTitle();
                }
            } else {
                inputs.documentPrefixSpan.empty();
                inputs.documentNumberTitleSpan.empty();
            }
        },

        appendDocumentTitle: function () {
            /// <summary>Append the document title to the document number.</summary>

            inputs.documentNumberTitleSpan.text("-" + inputs.titleInput.val());
        }
    };
}();