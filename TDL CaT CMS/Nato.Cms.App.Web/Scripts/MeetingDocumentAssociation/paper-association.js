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

            inputs.documentNumberInputs = [inputs.titleInput, inputs.meetingInput, inputs.sequenceNumberInput, inputs.documentOwnerId];
            console.log(inputs.documentOwnerId)
            $(inputs.titleInput).focus();
            paperAssociation.bindEventHandlers();
            paperAssociation.updatePrefix();

            paperAssociation.setGenerationType();
        },

        bindEventHandlers: function () {
            /// <summary>Bind the event handlers for the form.</summary>

            inputs.releasabilityInput.change(paperAssociation.onReleasabilityChange);
            inputs.documentOwnerId.change(paperAssociation.onSequenceGenerationTypeInputChange);
            inputs.sequenceGenerationTypeInput.change(paperAssociation.onSequenceGenerationTypeInputChange);

            $(inputs.sequenceNumberInput).bind("propertychange change click keyup input paste", paperAssociation.updateTitleAndSequenceNumber);

            $(inputs.titleInput).bind("propertychange change click keyup input paste", function () {
                paperAssociation.updateTitleAndSequenceNumber();
            });

            $(inputs.meetingInput).bind("change", function () {
                paperAssociation.updatePrefix();
            });
        },

        onSequenceGenerationTypeInputChange: function (){
            /// <summary>Show/Hide the Document number, depending on the user's selection.</summary>

            paperAssociation.updatePrefix();
            inputHelpers.changeFormGroupVisibility(inputs.sequenceNumberInput, $(this).val() === "False");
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

        setGenerationType: function() {
                /// <summary>Sets the type of generation.</summary>

                inputHelpers.changeFormGroupVisibility(inputs.sequenceNumberInput, paperAssociation.isAutomaticallyGenerated() === false);
        },

        isAutomaticallyGenerated: function () {
            /// <summary>Return a value indicating whether the sequence number is automatically generated.</summary>
            /// <returns type="boolean">Value indicating whether the sequence number is automatically generated.</returns>

            return $("#automatic-option").prop("checked") === true;
        },

        canCheckForDocumentNumber: function () {
            /// <summary>Returns a boolean value as to whether the conditions have been met to request a new document number.</summary>
            /// <returns type="Boolean">Value as to whether the conditions have been met to request a new document number.</returns>

            var canCheck = inputs.documentNumberInputs.every(function (input) {
                return input.val() !== "";
            });

            if (canCheck === false) {
                documentNumberSet = false;
            }

            return canCheck;
        },

        getDocumentPrefix: function () {
            /// <summary>Retrieve and append the document prefix.</summary>

            documentNumberSet = true;

            paperAssociation.clearDocumentNumber();
            inputs.documentNumberTitleSpan.text("Loading...");

            var jsonData = {
                MeetingId: inputs.meetingInput.val(),
                PaperDocumentTypeId: inputs.paperDocumentTypeId,
                GetFullNumber: paperAssociation.isAutomaticallyGenerated(),
                DocumentOwnerId: inputHelpers.getValueAsInt(inputs.documentOwnerId)
            };

            $.ajax(options.paperNumberUrl,
                {
                    data: JSON.stringify(jsonData),
                    contentType: "application/json",
                    method: "POST"
                })
            .done(function (response) {
                if (response.Success === true) {
                    inputs.documentPrefixSpan.text(response.Values);
                    paperAssociation.appendDocumentNumberAndTitle();
                }
            })
            .fail(function () {
                documentNumberSet = false;
                paperAssociation.clearDocumentNumber();
                inputs.documentNumberTitleSpan.text("Error Loading Document Number");
            });
        },

        updatePrefix: function () {
            /// <summary>Update the prefix for the document number, if appropriate.</summary>

            if(paperAssociation.canCheckForDocumentNumber()){
                paperAssociation.getDocumentPrefix();
            } else {
                paperAssociation.clearDocumentNumber();
            }
        },

        updateTitleAndSequenceNumber: function () {
            /// <summary>Update the document number title element.</summary>

            if (paperAssociation.canCheckForDocumentNumber()) {
                if ($(inputs.documentPrefixSpan).text() === '') {
                    if (documentNumberSet === false)
                    {
                        paperAssociation.getDocumentPrefix();
                    }
                } else {
                    paperAssociation.appendDocumentNumberAndTitle();
                }
            } else {
                paperAssociation.clearDocumentNumber();
            }
        },

        clearDocumentNumber: function () {
            ///<summary>Clear the document number fields.</summary>

            inputs.documentPrefixSpan.empty();
            inputs.documentNumberTitleSpan.empty();
            inputs.sequenceTitleInput.empty();
        },

        appendDocumentNumberAndTitle: function () {
            /// <summary>Append the document title to the document number.</summary>

            if (paperAssociation.isAutomaticallyGenerated() === false)
            {
                inputs.sequenceTitleInput.text(
                    "-"
                    + options.paperTypeAbbreviation
                    + paperAssociation.leftPad(inputs.sequenceNumberInput.val(), 2));
            }

            inputs.documentNumberTitleSpan.text("-" + inputs.titleInput.val());
        },

        leftPad: function (number, targetLength) {
            /// <summary>Pads a number to a specified length.</summary>
            /// <param name="number" type="Number">Number to pad.</param>
            /// <param name="targetLength" type="Number">Digits to pad to.</param>
            /// <remarks>Based on http://stackoverflow.com/a/8043254 </remarks>

            var output = number + '';
            while (output.length < targetLength) {
                output = '0' + output;
            }
            return output;
        }
    };
}();
