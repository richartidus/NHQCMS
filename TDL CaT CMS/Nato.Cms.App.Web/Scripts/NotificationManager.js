"use strict";

function NotificationManager(notificationsUrl, requestInterval) {
    /// <summary>Initializes the notification manager.</summary>
    /// <param name="notificationsUrl" type="String">The URL used to retrieve the notifications partial.</param>
    /// <param name="requestInterval" type="Number">Milliseconds to wait before asking for more notifications.</param>

    /// <field name="_self" type="Object">Reference to this object for use in event callbacks.</field>
    var _self = this;

    /// <field name="_notificationsUrl" type="String">The URL used to retrieve the notifications partial.</field>
    var _notificationsUrl = notificationsUrl;

    /// <field name="_requestInterval" type="Number">Milliseconds to wait before asking for more notifications.</field>
    var _requestInterval = requestInterval;

    this.getNotifications = function () {
        /// <summary>Retrieve the notifications for the current user, and replace the partial view.</summary>
        /// <remarks>
        /// The success callback of this method will check for more notifications after the interval has passed.
        /// </remarks>

        $.get(_notificationsUrl, _self.onGetNotificationsSuccess)
            .fail(_self.onGetNotificationsFailure);
    }

    this.onGetNotificationsSuccess = function(returnedData) {
        /// <summary>Replace the notifications partial view with the data returned.</summary>
        /// <param name="returnedData" type="String">The partial view, in HTML format, of the notifications.</param>
        /// <remarks>
        /// This method will set a timeout to check for more notifications after the interval has passed.
        /// </remarks>

        var openNotificationId = $(".nav-notification.open").attr("id");

        $("#navBarContainer").html(returnedData);

        if (openNotificationId) {
            $("#" + openNotificationId).addClass("open");
        }

        // Check for more notifications after the interval.
        setTimeout(_self.getNotifications, _requestInterval);
    }

    this.onGetNotificationsFailure = function () {
        /// <summary>Sets up a timeout to try and get notifications again after the interval has passed.</summary>

        setTimeout(_self.getNotifications, _requestInterval);
    }
}