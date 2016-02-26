"use strict";
var modalHelpers = {
    //Helpers for working with Bootstrap Modals.

    setModalProcessing: function (modal) {
        /// <summary>Removes any modal body, hides the footer and shows a processing message.</summary>
        /// <param name="modal" type="Object">jQuery object of the modal to set processing on.</param>

        modalHelpers.setFooterVisibility(modal, false);
        modalHelpers.setBodyHtml(modal, '<i class="fa fa-spinner fa-spin"></i> Processing...');
    },

    setModalComplete: function (modal, content) {
        /// <summary>Sets the HTML of the modals body and shows the footer.</summary>
        /// <param name="modal" type="Object">jQuery object of the modal to update.</param>
        /// <param name="content" type="string">The HTML to display in the modals body.</param>

        modalHelpers.setBodyHtml(modal, content);
        modalHelpers.setFooterVisibility(modal, true);
    },

    setBodyHtml: function(modal, content) {
        /// <summary>Sets the HTML of the modals body.</summary>
        /// <param name="modal" type="Object">jQuery object of the modal to update.</param>
        /// <param name="content" type="string">The HTML to display in the modals body.</param>

        modal.find(".modal-body").html(content);
    },

    setFooterVisibility: function (modal, show) {
        /// <summary>Toggles display of the footer of a modal.</summary>
        /// <param name="modal" type="Object">jQuery object of the modal to toggle the footer on.</param>
        /// <param name="show" type="boolean">True to show the modal's footer; false to hide.</param>

        var modalFooter = modal.find(".modal-footer");

        if (show) {
            modalFooter.removeClass("hide");
        } else {
            modalFooter.addClass("hide");
        }
    }
};
