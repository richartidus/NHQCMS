using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Workflows.RequestAccess
{
    /// <summary>
    /// Interface for classes that handle access request data.
    /// </summary>
    public interface IAccessRequest
    {
        int? GroupId { get; set; }
        Account.Roles? UserType { get; set; }
        int Id { get; set; }
        User.Statuses? Status { get; set; }
        User.SubStatuses? SubStatus { get; set; }
        int? RankId { get; set; }
        int? TitleId { get; set; }
        int RankTitleId { get; set; }
        string RankTitle { get; set; }
        string Nationality { get; set; }
        string LastName { get; set; }
        string FirstName { get; set; }
        int NationId { get; set; }
        string Organisation { get; set; }
        string Position { get; set; }
        string Email { get; set; }
        string AdditionalEmail { get; set; }
        string NsnDsn { get; set; }
        string Phone { get; set; }
        string Fax { get; set; }
        string AddressLine1 { get; set; }
        string AddressLine2 { get; set; }
        string AddressLine3 { get; set; }
        string City { get; set; }
        string State { get; set; }
        string ZipCode { get; set; }
        int CountryId { get; set; }
        int? OrganisationId { get; set; }
        int? AssociatedBodyId { get; set; }
    }
}
