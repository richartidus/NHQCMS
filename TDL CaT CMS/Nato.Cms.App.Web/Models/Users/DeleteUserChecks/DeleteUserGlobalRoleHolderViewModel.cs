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
    /// View model for delete <see cref="User"/> - <see cref="Nhqc3sGlobalRole"/> holder check.
    /// </summary>
    public class DeleteUserGlobalRoleHolderViewModel : IDeleteUserViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserGlobalRoleHolderViewModel"/> class.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserGlobalRoleRequest"/> to initialize the <see cref="DeleteUserGlobalRoleHolderViewModel"/> with.</param>
        public DeleteUserGlobalRoleHolderViewModel(DeleteUserGlobalRoleRequest domainModel)
        {
            domainModel.EnsureNotNull(nameof(domainModel));

            UserId = domainModel.UserId;
            IsDirector = domainModel.IsDirector;
            IsDeputyDirector = domainModel.IsDeputyDirector;
            IsNationalCoViceChairman = domainModel.IsNationalCoViceChairman;
            IsDgims = domainModel.IsDgims;
            IsLastiHubPublishingMember = domainModel.IsLastiHubPublishingMember;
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
        public bool CanBeDeleted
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
        public int ActionsRequired
        {
            get
            {
                var rulesToValidate = new List<bool>()
                {
                    IsDirector,
                    IsDeputyDirector,
                    IsNationalCoViceChairman,
                    IsDgims,
                    IsLastiHubPublishingMember
                };

                return rulesToValidate.Count(rule => rule);
            }
        }

        /// <summary>
        /// Gets the <see cref="DeleteUserRequestType"/> of the <see cref="IDeleteUserViewModel"/>.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.GlobalRole;

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; set; }
    }
}