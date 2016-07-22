'use strict';
var ajaxModalHelpers = {
    // Helper methods for working with a modal loaded via AJAX. Used in conjunction with AjaxHelperExtensions.

    onBegin: function (modalTitle) {
        /// <summary>Event handler to run before the AJAX request for a modal is sent.</summary>
        /// <param name="modalTitle" type="string">The title to display on the model.</param>

        // Update the title of the modal.
        $('#ajaxModal').find('.modal-title').text(modalTitle);

        // Add a loading message to the modal and show it.
        modalHelpers.setModalProcessing($('#ajaxModal'));
        $('#ajaxModal').modal('show');
    }
}
