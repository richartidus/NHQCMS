namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events
{
    /// <summary>
    /// Represents the scope of a <see cref="BaseCalendarEvent"/>.
    /// </summary>
    public enum CalendarEventScope
    {
        /// <summary>
        /// Indicates that the scope of the event is for a meeting.
        /// </summary>
        Meeting = 0,

        /// <summary>
        /// Indiciates that the scope of a event is a calendar event.
        /// </summary>
        Calendar = 1
    }
}
