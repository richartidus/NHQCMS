namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="OfficeSymbol"/> models for use in tests.
    /// </summary>
    public static class NotificationModels
    {
        /// <summary>
        /// Gets a <see cref="Notification"/> which is considered to be valid in tests.
        /// </summary>
        /// <returns>Object that is considered valid in tests.</returns>
        public static Notification GetValidNotification()
        {
            const int validNotificationId = 1;

            return new Notification(validNotificationId)
            {
                User = UserModels.GetValidUser()
            };
        }
    }
}
