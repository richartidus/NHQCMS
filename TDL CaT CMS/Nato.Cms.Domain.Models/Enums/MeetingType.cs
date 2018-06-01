using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Initializes a new instance of <see cref="MeetingType"/>.
    /// </summary>
    public enum MeetingType
    {
        /// <summary>
        /// To indicate whether it is the user's first meeting.
        /// </summary>
        [Display(Name = "First Meeting")]
        FirstMeeting = 0,

        /// <summary>
        /// To indicate whether it is the user's last meeting.
        /// </summary>
        [Display(Name = "Last Meeting")]
        LastMeeting = 1,

        /// <summary>
        /// When neither of the other options apply to the user.
        /// </summary>
        [Display(Name = "Not Applicable")]
        NotApplicable = 3
    }
}
