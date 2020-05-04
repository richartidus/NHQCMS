using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - last <see cref="AccountRole.HeadOfDelegation"/> check.
    /// </summary>
    public class DeleteUserLastHeadOfDelegationViewModel : IDeleteUserViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastHeadOfDelegationViewModel"/> class.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserLastHeadOfDelegationRequest"/> to initialize the <see cref="DeleteUserLastHeadOfDelegationViewModel"/> with.</param>
        public DeleteUserLastHeadOfDelegationViewModel(DeleteUserLastHeadOfDelegationRequest domainModel)
        {
            domainModel.EnsureNotNull(nameof(domainModel));

            UserId = domainModel.UserId;
            Groups = domainModel.Groups
                .Select(group => new DeleteUserLastHeadOfDelegationItemViewModel(group, domainModel.UserId));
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
        public bool CanBeDeleted => Groups == null
                    || Groups.Any() == false;

        /// <summary>
        /// Gets the number of actions required.
        /// </summary>
        public int ActionsRequired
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

        /// <summary>
        /// Gets the <see cref="DeleteUserRequestType"/> of the <see cref="IDeleteUserViewModel"/>.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.LastHeadOfDelegation;

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; set; }
    }
}