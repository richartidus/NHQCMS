using System;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    public class AccessRequest : IAccessRequest
    {
        /// <summary>
        /// The ID of the user within the CMS database.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The Id of the users rank or title.
        /// </summary>
        public int RankTitleId { get; set; }

        /// <summary>
        /// The rank/title of the user as a string. Used for views.
        /// </summary>
        public string RankTitle { get; set; }

        /// <summary>
        /// The nationality of the user as a string. Used for views.
        /// </summary>
        public string Nationality { get; set; }

        /// <summary>
        /// The ID of the group the user is requesting an account in.
        /// </summary>
        public int? GroupId { get; set; }

        /// <summary>
        /// The role the user has requested in the group.
        /// </summary>
        public Role? UserType { get; set; }

        /// <summary>
        /// The status the user belongs to.
        /// </summary>
        public User.Statuses? Status { get; set; }

        /// <summary>
        /// The users sub status within their status (e.g. Military, Civilian).
        /// </summary>
        public User.SubStatuses? SubStatus { get; set; }

        /// <summary>
        /// The users NATO Rank.
        /// Only used for views; controllers need to bind this to the RankTitleId property.
        /// </summary>
        public int? RankId { get; set; }

        /// <summary>
        /// The users title.
        /// Only used for views; controllers need to bind this to the RankTitleId property.
        /// </summary>
        public int? TitleId { get; set; }

        /// <summary>
        /// The last name of the user.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// The first name of the user.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// The ID of the users nationality.
        /// </summary>
        public int NationId { get; set; }

        /// <summary>
        /// The organisation / company the user belongs to.
        /// </summary>
        public string Organisation { get; set; }

        /// <summary>
        /// The users job or position within their organisation.
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// The users email address.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// An additional email address for the user.
        /// </summary>
        public string AdditionalEmail { get; set; }

        /// <summary>
        /// The users NSN or DSN number.
        /// </summary>
        public string NsnDsn { get; set; }

        /// <summary>
        /// The users phone number.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// The users Fax number.
        /// </summary>
        public string Fax { get; set; }

        /// <summary>
        /// The 1st line of the users address.
        /// </summary>
        public string AddressLine1 { get; set; }

        /// <summary>
        /// The 2nd line of the users address.
        /// </summary>
        public string AddressLine2 { get; set; }

        /// <summary>
        /// The 3rd line of the users address.
        /// </summary>
        public string AddressLine3 { get; set; }

        /// <summary>
        /// The city the users address is in.
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// The state/county of the users address.
        /// </summary>
        public string State { get; set; }

        /// <summary>
        /// The ZIP/Post code of the users address.
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// The country of the users address.
        /// </summary>
        public int CountryId { get; set; }

        /// <summary>
        /// ID of the NATO organisation the user belongs to.
        /// </summary>
        public int? OrganisationId { get; set; }

        /// <summary>
        /// ID of the associated body the user is associated with.
        /// </summary>
        public int? AssociatedBodyId { get; set; }

        /// <summary>
        /// The ID of the NATO Agency the request is for.
        /// </summary>
        public int? NatoAgencyId { get; set; }

        /// <summary>
        /// The reason the user is requesting access.
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// Gets or sets the military service the user is identified by.
        /// </summary>
        public int? MilitaryServiceId { get; set; }
    }
}
