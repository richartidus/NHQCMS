"use strict";

function getNotifications(url) {
    /// <summary>Retrieve the notifications for the current user, and append the partial view.</summary>

    $.get(url, function (data) {
        /// <summary> Append the partial view returned.</summary>
        /// <param name="data" type="String">The partial view, in HTML format, of the notifications.</param>

        var openNotification = $(".nav-notification.open");

        $("#navBarContainer").html(data);

        if (openNotification) {
            $(openNotification).addClass("open");
        }
    });
}