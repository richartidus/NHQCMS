using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Interface for classes that handle access request data.
    /// </summary>
    public interface IAccessRequest
    {
        /// <summary>
        /// Gets or sets the Status of the user (e.g. NATO, National). Nullable so select lists can default to blank.
        /// </summary>
        Statuses? Status { get; set; }

        /// <summary>
        /// Gets or sets the Status of the user within their primary status (e.g. Military, Civilian).
        /// </summary>
        SubStatuses? SubStatus { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the NATO Organisation the request is for.
        /// </summary>
        int? OrganisationId { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="OfficeSymbol"/> the user uses.
        /// </summary>
        int? OfficeSymbolId { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the Support Staff group the request is for.
        /// </summary>
        int? AssociatedBodyId { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the group the request to join is for.
        /// </summary>
        int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the <see cref="MilitaryService"/> the request to join is for.
        /// </summary>
        int? MilitaryServiceId { get; set; }

        /// <summary>
        /// Gets or sets the Role the user is requesting within the group.
        /// </summary>
        Role? UserType { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the users rank.
        /// </summary>
        int? RankId { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the users title.
        /// </summary>
        int? TitleId { get; set; }

        /// <summary>
        /// Gets or sets the NATO Grade (civilian) ID of the users title.
        /// </summary>
        int? NatoGradeCivilianId { get; set; }

        /// <summary>
        /// Gets or sets the Users last name.
        /// </summary>
        string LastName { get; set; }

        /// <summary>
        /// Gets or sets the Users first name.
        /// </summary>
        string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the users nationality.
        /// </summary>
        int NationId { get; set; }

        /// <summary>
        /// Gets or sets the Organisation/company the user belongs to.
        /// </summary>
        string Organisation { get; set; }

        /// <summary>
        /// Gets or sets the Users position within their organisation/company.
        /// </summary>
        string Position { get; set; }

        /// <summary>
        /// Gets or sets the Users primary email address.
        /// </summary>
        string Email { get; set; }

        /// <summary>
        /// Gets or sets the Users secondary email address.
        /// </summary>
        string AdditionalEmail { get; set; }

        /// <summary>
        /// Gets or sets the Users NATO / National Communications Network number.
        /// </summary>
        string NsnDsn { get; set; }

        /// <summary>
        /// Gets or sets the Users phone number.
        /// </summary>
        string Phone { get; set; }

        /// <summary>
        /// Gets or sets the Users fax number.
        /// </summary>
        string Fax { get; set; }

        /// <summary>
        /// Gets or sets the 1st line of the users address.
        /// </summary>
        string AddressLine1 { get; set; }

        /// <summary>
        /// Gets or sets the 2nd line of the users address.
        /// </summary>
        string AddressLine2 { get; set; }

        /// <summary>
        /// Gets or sets the 3rd line of the users address.
        /// </summary>
        string AddressLine3 { get; set; }

        /// <summary>
        /// Gets or sets the City user is in.
        /// </summary>
        string City { get; set; }

        /// <summary>
        /// Gets or sets the State/country user is in.
        /// </summary>
        string State { get; set; }

        /// <summary>
        /// Gets or sets the Zip/post code user is in.
        /// </summary>
        string ZipCode { get; set; }

        /// <summary>
        /// Gets or sets the country user is in.
        /// </summary>
        int CountryId { get; set; }

        /// <summary>
        /// Gets or sets the reason the user is requesting access.
        /// </summary>
        string Reason { get; set; }
    }
}
