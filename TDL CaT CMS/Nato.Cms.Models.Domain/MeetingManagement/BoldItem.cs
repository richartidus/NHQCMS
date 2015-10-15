
namespace Nato.Cms.Models.Domain.MeetingManagement
{
    /// <summary>
    /// A Model should extend this if showing what meeting the Model was added at is important.
    /// </summary>
    public class BoldItem : DataStoreEntityBase
    {
        public BoldItem() { }

        public BoldItem(int id) : base(id) { }

        /// <summary>
        /// The <see cref="Meeting"/> that the item was added at.
        /// </summary>
        public virtual Meeting IntroducedAtMeeting { get; set; }

        /// <summary>
        /// Check if this item was added at the Meeting being accessed using a <see cref="Meeting"/> object.
        /// </summary>
        /// <param name="meeting">The Meeting being accessed.</param>
        /// <returns>True if the item was added at this Meeting, otherwise false.</returns>
        public bool ItemWasAddedAtMeeting(Meeting meeting)
        {
            return ItemWasAddedAtMeeting(meeting.Id);
        }

        /// <summary>
        /// Check if this item was added at the Meeting being accessed using the <see cref="Meeting"/> Id.
        /// </summary>
        /// <param name="meetingId">The Meeting being accessed.</param>
        /// <returns>True if the item was added at this Meeting, otherwise false.</returns>
        public bool ItemWasAddedAtMeeting(int meetingId)
        {
            return IntroducedAtMeeting.Id == meetingId;
        }

        /// <summary>
        /// Check if the item was added at a previous meeting or at the meeting passed in.
        /// </summary>
        /// <param name="meeting">The Meeting to check against.</param>
        /// <returns>True if the item was added at a previous Meeting.</returns>
        public bool ItemWasAddedAtSelectedOrPreviousMeeting(Meeting meeting)
        {
            return meeting.Start.Date >= IntroducedAtMeeting.Start.Date;
        }

        /// <summary>
        /// Check if the item was added at a previous meeting or at the meeting passed in.
        /// </summary>
        /// <param name="meeting">The Meeting to check against.</param>
        /// <returns>True if the item was added at a previous Meeting.</returns>
        public bool ItemWasAddedAtSelectedOrPreviousMeeting(Meeting meeting)
        {
            return meeting.Start.Date > IntroducedAtMeeting.Start.Date || meeting.Status == IntroducedAtMeeting.Status;
        }
    }
}
