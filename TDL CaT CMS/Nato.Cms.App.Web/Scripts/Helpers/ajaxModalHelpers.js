'use strict';
var modalHelpers;

var ajaxModalHelpers = {
    // Helper methods for working with a modal loaded via AJAX. Used in conjunction with AjaxHelperExtensions.

    /// <param name="xhrLastRequest" type="Object">The last AjaxModal XHR request to be made.</param>
    xhrLastRequest: null,

    onBegin: function (xhr, modalTitle, modalDialogCss) {
        /// <summary>Event handler to run before the AJAX request for a modal is sent.</summary>
        /// <param name="xhr" type="Object">
        /// The XMLHttpRequest that will be executed after this method. Provided via MVC's AjaxHelpers.
        /// </param>
        /// <param name="modalTitle" type="string">The title to display on the model.</param>

        // Abort any existing AjaxModal requests.
        this.abortLastRequest();

        // Reset the modal to ensure the DOM contains the correct elements.
        this.resetContentStructure();

        // Update the title of the modal.
        this.setTitle(modalTitle);

        // Reset and apply CSS classes to the dialog.
        $('#ajaxModal .modal-dialog').attr('class', 'modal-dialog');
        $('#ajaxModal .modal-dialog').addClass(modalDialogCss);

        // Add a loading message to the modal and show it.
        modalHelpers.setModalProcessing($('#ajaxModal'));
        $('#ajaxModal').modal('show');

        // Set the last request property to the request that is about to be started.
        this.xhrLastRequest = xhr;
    },

    onFailure: function (responseDetails) {
        /// <summary>Adds the response from the server to the modal-body element on failure.</summary>
        /// <param name="responseDetails" type="Object">The response from the server.</param>

        var modalBody = $('#ajaxModal').find('.modal-body');

        if (responseDetails.status === 0 && !responseDetails.responseText) {
            // Could not contact server or server couldn't get response back (i.e. network issues).
            // Show generic error message.
            modalBody.html('<div class="alert alert-danger" role="alert">Unable to contact server.</div>');
        } else {
            // Error was server-side, show response from server.
            modalBody.html(responseDetails.responseText);
        }
    },

    replaceResponse: function (response) {
        /// <summary>Replace the modal content with a response from the server.</summary>
        /// <param name="response" type="object">Response from the server.</param>

        $('#ajaxModal').find('#ajaxModalContent').html(response);
    },

    abortLastRequest: function() {
        /// <summary>Aborts the last XHR request to be made.</summary>
        /// <remarks>
        /// This prevents the modal from loading over itself if a user clicks an AjaxModal link repeatedly.
        /// </remarks>

        if (this.xhrLastRequest !== null) {
            this.xhrLastRequest.abort();
        }
    },

    resetContentStructure: function () {
        /// <summary>Resets the contents of #ajaxModalContent to be an empty body and footer.</summary>

        $('#ajaxModalContent').empty();
        $('#ajaxModalContent').append($('<div/>').addClass('modal-body'));
        $('#ajaxModalContent').append($('<div/>').addClass('modal-footer'));
    },

    show: function () {
        /// <summary>Shows the ajax modal.</summary>

        $("#ajaxModal").modal('show');
    },

    setTitle: function (modalTitle) {
        /// <summary>Sets the title of the AJAX modal.</summary>
        /// <param name="modalTitle" type="string">Title for the AJAX modal.</param>

        $('#ajaxModal .modal-title').text(modalTitle);
    },

    setSizeSmall: function () {
        /// <summary>Sets the size of the modal to small.</summary>

        $('#ajaxModal .modal-dialog').removeClass('modal-md');
        $('#ajaxModal .modal-dialog').removeClass('modal-lg');
        $('#ajaxModal .modal-dialog').addClass('modal-sm');
    },

    setSizeMedium: function () {
        /// <summary>Sets the size of the modal to medium.</summary>

        $('#ajaxModal .modal-dialog').removeClass('modal-sm');
        $('#ajaxModal .modal-dialog').removeClass('modal-lg');
        $('#ajaxModal .modal-dialog').addClass('modal-md');
    },

    setSizeLarge: function () {
        /// <summary>Sets the size of the modal to large.</summary>

        $('#ajaxModal .modal-dialog').removeClass('modal-sm');
        $('#ajaxModal .modal-dialog').removeClass('modal-md');
        $('#ajaxModal .modal-dialog').addClass('modal-lg');
    }
}
