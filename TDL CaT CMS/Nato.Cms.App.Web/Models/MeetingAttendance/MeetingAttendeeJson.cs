using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.MeetingAttendance
{
    /// <summary>
    /// Represents an attendee of a <see cref="Meeting"/>, within a Json object.
    /// </summary>
    public class MeetingAttendeeJson
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendeeJson"/> class.
        /// </summary>
        /// <param name="user">User to construct the Json object with.</param>
        public MeetingAttendeeJson(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "Meeting cannot be null.");
            }

            AttendeeName = user.FullName;
            Nation = user.Nationality.Name;
            Organisation = user.Organisation;
            EmailAddress = user.Email;
            PhoneFax = $"{user.Phone} / {user.Fax}";
        }

        /// <summary>
        /// Gets or sets the name of the attendee.
        /// </summary>
        public string AttendeeName { get; set; }

        /// <summary>
        /// Gets or sets the nation that the attendee belongs to.
        /// </summary>
        public string Nation { get; set; }

        /// <summary>
        /// Gets or sets the organisation that the attendee belongs to.
        /// </summary>
        public string Organisation { get; set; }

        /// <summary>
        /// Gets or sets the email address for the attendee.
        /// </summary>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Gets or sets the phone / fax number for the attendee.
        /// </summary>
        public string PhoneFax { get; set; }
    }
}