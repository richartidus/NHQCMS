using System;
using System.Text;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings;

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
        public MeetingAttendeeJson(MeetingAttendee meetingAttendee)
        {
            if (meetingAttendee == null)
            {
                throw new ArgumentNullException(nameof(meetingAttendee), "Meeting Attendee cannot be null.");
            }

            var user = meetingAttendee.User;

            AttendeeName = GetName(meetingAttendee);
            Nation = $"{user.Nationality.Abbreviation}";
            MilitaryService = user.MilitaryService?.Abbreviation ?? "Civ";
            Organisation = GetOrganisation(user);
            EmailAddress = user.Email;
            RankTitle = user.NatoRankTitle.Name;
            PhoneFax = GetPhoneFax(user);
            ParticipatingEntity = user.GetUserOwner().Name;
        }

        /// <summary>
        /// Gets or sets the name of the attendee.
        /// </summary>
        public string AttendeeName { get; set; }

        /// <summary>
        /// Gets or sets the Rank or Title of the attendee.
        /// </summary>
        public string RankTitle { get; set; }

        /// <summary>
        /// Gets or sets the nation that the attendee belongs to.
        /// </summary>
        public string Nation { get; set; }

        /// <summary>
        /// Gets or sets the Military Service that the attendee has.
        /// </summary>
        public string MilitaryService { get; set; }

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

        /// <summary>
        /// Gets or sets the particpating entity for the attendee.
        /// </summary>
        public string ParticipatingEntity { get; set; }

        /// <summary>
        /// Gets or sets the Name value for the attendee.
        /// </summary>
        /// <param name="meetingAttendee"><see cref="MeetingAttendee"/> to retrieve value from.</param>
        /// <returns>Name value for a user.</returns>
        private string GetName(MeetingAttendee meetingAttendee)
        {
            var stringBuilder = new StringBuilder();

            stringBuilder.AppendLine(meetingAttendee.User.LastName);
            stringBuilder.AppendLine(meetingAttendee.User.FirstName);
            stringBuilder.AppendLine(string.Empty);
            stringBuilder.AppendLine(meetingAttendee.User.Position);
            stringBuilder.AppendLine(string.Empty);
            if (meetingAttendee.IsFirstMeeting && !meetingAttendee.IsLastMeeting)
            {
                stringBuilder.AppendLine("<i>(First meeting)</i>");
            }
            else if (!meetingAttendee.IsFirstMeeting && meetingAttendee.IsLastMeeting)
            {
                stringBuilder.AppendLine("<i>(Last meeting)</i>");
            }
            else if (meetingAttendee.IsFirstMeeting && meetingAttendee.IsLastMeeting)
            {
                stringBuilder.AppendLine("<i>(First and last meeting)</i>");
            }

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Gets or sets the Organisation value for the attendee.
        /// </summary>
        /// <param name="user">User to retrieve value from. </param>
        /// <returns>Organisation value for a user.</returns>
        private string GetOrganisation(User user)
        {
            var stringBuilder = new StringBuilder();

            stringBuilder.AppendLine(user.Organisation);

            if (string.IsNullOrWhiteSpace(user.AddressLine1) == false)
            {
                stringBuilder.AppendLine(user.AddressLine1);
            }

            if (string.IsNullOrWhiteSpace(user.AddressLine2) == false)
            {
                stringBuilder.AppendLine(user.AddressLine2);
            }

            if (string.IsNullOrWhiteSpace(user.AddressLine3) == false)
            {
                stringBuilder.AppendLine(user.AddressLine3);
            }

            if (string.IsNullOrWhiteSpace(user.City) == false)
            {
                stringBuilder.AppendLine(user.City);
            }

            stringBuilder.AppendLine(user.Country.Name);
            stringBuilder.AppendLine(user.ZipCode);

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Gets or sets the Phone/Fax value for the attendees.
        /// </summary>
        /// <param name="user">User to retrieve value from.</param>
        /// <returns>Phone/Fax value for a user.</returns>
        private string GetPhoneFax(User user)
        {
            var stringBuilder = new StringBuilder();

            stringBuilder.AppendLine($"Phone {user.Phone}");

            if (string.IsNullOrWhiteSpace(user.NsnDsn) == false)
            {
                stringBuilder.AppendLine($"Mil Network {user.NsnDsn}");
            }

            if (string.IsNullOrWhiteSpace(user.Fax) == false)
            {
                stringBuilder.AppendLine($"Fax {user.Fax}");
            }

            return stringBuilder.ToString();
        }
    }
}