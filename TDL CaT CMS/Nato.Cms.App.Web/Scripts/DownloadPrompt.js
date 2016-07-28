"use strict";
(function ($) {
    $.fn.DownloadPrompt = function () {
        /// <summary>Initialize the Download Prompt module</summary>

        var anchorElement = $(this);

        bindEventHandler();

        function bindEventHandler() {
            /// <summary>Bind the event handler to the anchor tag element.</summary>

            anchorElement.click(function (event) {
                /// <summary>Upon anchor tag click, prevent the event and show the prompt.</summary>
                /// <param name="event" type="Object">Event that fired.</param.

                event.preventDefault();
                showPrompt();
            });
        }

        function showPrompt() {
            /// <summary>Show the prompt dialog box.</summary>

            bootbox.dialog({
                message: "Document has been checked out by another user, and may not be the most recent version. Continue?",
                title: "Confirm Download",
                buttons: {
                    "Cancel": {
                        label: "Cancel",
                        function (){

                        }
                    },
                    "Download": {
                        label: "Download Anyway",
                        callback: function () {
                            /// <summary>Redirect the user to the original location defined by the anchor tag.</summary>

                                window.location = anchorElement.attr('href');
                            }
                        }
                    }
                }
            )};
        }
    }
)(jQuery);