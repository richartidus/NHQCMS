using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - <see cref="CmsGlobalRole"/> holder check.
    /// </summary>
    public class DeleteUserGlobalRoleHolderViewModel : BaseDeleteUserChecksModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserGlobalRoleHolderViewModel"/> class.
        /// </summary>
        /// <param name="deleteUserGlobalRoleRequest">The domain model to initialize the view model with.</param>
        public DeleteUserGlobalRoleHolderViewModel(DeleteUserGlobalRoleRequest deleteUserGlobalRoleRequest)
        {
            if (deleteUserGlobalRoleRequest == null)
            {
                throw new ArgumentNullException(nameof(deleteUserGlobalRoleRequest), "Cannot be null");
            }

            UserId = deleteUserGlobalRoleRequest.UserId;
            IsDirector = deleteUserGlobalRoleRequest.IsDirector;
            IsDeputyDirector = deleteUserGlobalRoleRequest.IsDeputyDirector;
            IsNationalCoViceChairman = deleteUserGlobalRoleRequest.IsNationalCoViceChairman;
            IsDgims = deleteUserGlobalRoleRequest.IsDgims;
            IsLastiHubPublishingMember = deleteUserGlobalRoleRequest.IsLastiHubPublishingMember;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserGlobalRoleHolderViewModel"/> class.
        /// </summary>
        public DeleteUserGlobalRoleHolderViewModel()
        {
        }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> being deleted is a <see cref="GlobalRole.Director"/>.
        /// </summary>
        public bool IsDirector { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> being deleted is a <see cref="GlobalRole.DeputyDirector"/>.
        /// </summary>
        public bool IsDeputyDirector { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> being deleted is a <see cref="GlobalRole.NationalCoViceChairman"/>.
        /// </summary>
        public bool IsNationalCoViceChairman { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> being deleted is a <see cref="GlobalRole.Dgims"/>.
        /// </summary>
        public bool IsDgims { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> being deleted is the last member of <see cref="GlobalRole.iHubPublishing"/>.
        /// </summary>
        public bool IsLastiHubPublishingMember { get; set; }

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public override bool CanBeDeleted
        {
            get
            {
                var actions = new List<bool>()
                {
                    IsDirector == false,
                    IsDeputyDirector == false,
                    IsNationalCoViceChairman == false,
                    IsDgims == false,
                    IsLastiHubPublishingMember == false
                };

                return actions.All(action => action);
            }
        }

        /// <summary>
        /// Gets the number of actions required.
        /// </summary>
        public override int ActionsRequired
        {
            get
            {
                var returnResult = 0;

                if (IsDirector)
                {
                    returnResult++;
                }

                if (IsDeputyDirector)
                {
                    returnResult++;
                }

                if (IsNationalCoViceChairman)
                {
                    returnResult++;
                }

                if (IsDgims)
                {
                    returnResult++;
                }

                if (IsLastiHubPublishingMember)
                {
                    returnResult++;
                }

                return returnResult;
            }
        }
    }
}