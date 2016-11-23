using System;
using System.Text;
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

            AttendeeName = user.DisplayName;
            Nation = $"{user.Nationality.Abbreviation}";
            MilitaryService = user.MilitaryService?.Abbreviation ?? "N/A";
            Organisation = GetOrganisation(user);
            EmailAddress = GetEmailAddress(user);
            RankTitle = user.NatoRankTitle.Name;
            PhoneFax = GetPhoneFax(user);
            ParticipatingEntity = user.GetParticipatingEntity().Name;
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
        /// Gets or sets the Organisation value for the attendee.
        /// </summary>
        /// <param name="user">User to retrieve value from. </param>
        /// <returns>Organisation value for a user.</returns>
        private string GetOrganisation(User user)
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.AppendLine(user.Organisation);
            stringBuilder.AppendLine(user.AddressLine1);
            stringBuilder.AppendLine(user.AddressLine2);
            stringBuilder.AppendLine(user.AddressLine3);
            stringBuilder.AppendLine(user.City);
            stringBuilder.AppendLine(user.Country.Name);
            stringBuilder.AppendLine(user.ZipCode);

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Gets or sets the Email value for the atendee.
        /// </summary>
        /// <param name="user">User to retrieve value from.</param>
        /// <returns>Email addresss value for a user.</returns>
        private string GetEmailAddress(User user)
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.AppendLine(user.Email);
            stringBuilder.AppendLine(user.AdditionalEmail);

            return stringBuilder.ToString();
        }

        /// <summary>
        /// Gets or sets the Phone/Fax value for the attendees.
        /// </summary>
        /// <param name="user">User to retrieve value from.</param>
        /// <returns>Email address value for a user.</returns>
        private string GetPhoneFax(User user)
        {
            var stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"Phone {user.Phone}");
            if (user.NsnDsn != null)
            {
                stringBuilder.AppendLine($"Mil Network {user.NsnDsn}");
            }

            if (user.Fax != null)
            {
                stringBuilder.AppendLine($"Fax {user.Fax}");
            }

            return stringBuilder.ToString();
        }
    }
}