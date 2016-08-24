'use strict';
var ajaxModalHelpers = {
    // Helper methods for working with a modal loaded via AJAX. Used in conjunction with AjaxHelperExtensions.

    onBegin: function (modalTitle) {
        /// <summary>Event handler to run before the AJAX request for a modal is sent.</summary>
        /// <param name="modalTitle" type="string">The title to display on the model.</param>

        // Reset the modal to ensure the DOM contains the correct elements.
        this.resetContentStructure();

        // Update the title of the modal.
        $('#ajaxModal').find('.modal-title').text(modalTitle);

        // Add a loading message to the modal and show it.
        modalHelpers.setModalProcessing($('#ajaxModal'));
        $('#ajaxModal').modal('show');
    },

    onFailure: function (responseDetails) {
        /// <summary>Adds the response from the server to the modal-body element on failure.</summary>

        $('#ajaxModal').find('.modal-body').html(responseDetails.responseText);
    },

    resetContentStructure: function () {
        /// <summary>Resets the contents of #ajaxModalContent to be an empty body and footer.</summary>

        $('#ajaxModalContent').empty();
        $('#ajaxModalContent').append($('<div/>').addClass('modal-body'));
        $('#ajaxModalContent').append($('<div/>').addClass('modal-footer'));
    }
}
