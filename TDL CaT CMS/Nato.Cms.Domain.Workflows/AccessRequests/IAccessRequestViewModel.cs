using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Interface for classes that handle access request data.
    /// </summary>
    public interface IAccessRequestViewModel : IUserDetailsViewModel
    {
        /// <summary>
        /// Gets or sets the Database ID of the Support Staff group the request is for.
        /// </summary>
        int? AssociatedBodyId { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the group the request to join is for.
        /// </summary>
        int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets the Role the user is requesting within the group.
        /// </summary>
        AccountRole? UserType { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the users nationality.
        /// </summary>
        //int NationId { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the users delegation.
        /// </summary>
        //int? DelegationId { get; set; }

        /// <summary>
        /// Gets or sets the Users primary email address.
        /// </summary>
        string Email { get; set; }

        /// <summary>
        /// Gets or sets the Users NATO / National Communications Network number.
        /// </summary>
        string NsnDsn { get; set; }

        /// <summary>
        /// Gets or sets the reason the user is requesting access.
        /// </summary>
        string Reason { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="MultinationalOrganisation"/> the user is requesting (if applicable).
        /// </summary>
        int? MultinationalOrganisationId { get; set; }
    }
}
