"use strict";

function NotificationManager(notificationsUrl) {
    /// <summary>Initializes the notification manager.</summary>
    /// <param name="notificationsUrl" type="String">The URL used to retrieve the notifications partial.</param>

    var url = notificationsUrl;

    this.getNotifications = function () {
        /// <summary>Retrieve the notifications for the current user, and append the partial view.</summary>

        $.get(url, function (data) {
            /// <summary> Append the partial view returned.</summary>
            /// <param name="data" type="String">The partial view, in HTML format, of the notifications.</param>

            var openNotificationId = $(".nav-notification.open").attr("id");

            $("#navBarContainer").html(data);

            if (openNotificationId) {
                $("#" + openNotificationId).addClass("open");
            }
        });
    }

}