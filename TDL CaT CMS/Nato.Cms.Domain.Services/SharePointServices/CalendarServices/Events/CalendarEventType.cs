using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events
{
    /// <summary>
    /// Event types for a Calendar Event.
    /// </summary>
    public enum CalendarEventType
    {
        /// <summary>
        /// Indicates the event type is a meeting.
        /// </summary>
        Meeting = 0,

        /// <summary>
        /// Indicates that the event type is for leave.
        /// </summary>
        Leave = 1,

        /// <summary>
        /// Indicates that the event type is for staff leave.
        /// </summary>
        Sick = 2,

        /// <summary>
        /// Indicates that the event type is for Temporary Duty.
        /// </summary>
        [Display(Name = "Temporary Duty (TDY)")]
        TDY = 3
    }
}