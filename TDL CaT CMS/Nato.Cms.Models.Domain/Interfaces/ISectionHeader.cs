using System;
namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// The Interface for the Section Header which is used in producing an Agenda and a Report.
    /// </summary>
    public interface ISectionHeader
    {
        /// <summary>
        /// A Section Header belongs to a Meeting, thus stores a Foreign Key to a Meeting.
        /// </summary>
        Meeting Meeting { get; set; }

        /// <summary>
        /// The FK to a Meeting.
        /// </summary>
        int MeetingId { get; set; }

        /// <summary>
        /// The name of the Section Header.
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// The reiterative position of a Section Header when displayed on the view.
        /// </summary>
        int Position { get; set; }
    }
}