using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - last <see cref="AccountRole.HeadOfDelegation"/> check.
    /// </summary>
    public class DeleteUserLastHeadOfDelegationViewModel : BaseDeleteUserChecksModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastHeadOfDelegationViewModel"/> class.
        /// </summary>
        /// <param name="deleteUserLastHeadOfDelegationRequest">The domain level model to initialize the view model with.</param>
        public DeleteUserLastHeadOfDelegationViewModel(DeleteUserLastHeadOfDelegationRequest deleteUserLastHeadOfDelegationRequest)
        {
            deleteUserLastHeadOfDelegationRequest.EnsureNotNull(nameof(deleteUserLastHeadOfDelegationRequest));

            UserId = deleteUserLastHeadOfDelegationRequest.UserId;
            Groups = deleteUserLastHeadOfDelegationRequest.GroupsUserIsLastHeadOfDelegationOf
                .Select(group => new DeleteUserLastHeadOfDelegationItemViewModel(group));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastHeadOfDelegationViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserLastHeadOfDelegationViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Group"/>(s) that the <see cref="User"/> is last <see cref="AccountRole.HeadOfDelegation"/> of.
        /// </summary>
        public IEnumerable<DeleteUserLastHeadOfDelegationItemViewModel> Groups { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is the last <see cref="AccountRole.HeadOfDelegation"/> of any <see cref="Group"/>.
        /// </summary>
        /// <returns>Value indicating whether the <see cref="User"/> is the last <see cref="AccountRole.HeadOfDelegation"/> of any <see cref="Group"/>.</returns>
        public override bool RequiresAction => Groups != null
                    && Groups.Any();

        /// <summary>
        /// Gets the number of actions required.
        /// </summary>
        public override int ActionsRequired
        {
            get
            {
                var returnResult = 0;
                if (Groups != null
                    && Groups.Any())
                {
                    returnResult = Groups.Count();
                }

                return returnResult;
            }
        }
    }
}