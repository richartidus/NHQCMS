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
    /// View model for delete <see cref="User"/> - Last group manager check.
    /// </summary>
    public class DeleteUserLastGroupManagerViewModel : IDeleteUserViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastGroupManagerViewModel"/> class.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserLastGroupManagerRequest"/> to initialize the <see cref="DeleteUserLastGroupManagerViewModel"/> with.</param>
        public DeleteUserLastGroupManagerViewModel(DeleteUserLastGroupManagerRequest domainModel)
        {
            domainModel.EnsureNotNull(nameof(domainModel));

            UserId = domainModel.UserId;
            Groups = domainModel.Groups
                .Select(group => new DeleteUserLastGroupManagerItemViewModel(group));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastGroupManagerViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserLastGroupManagerViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Group"/>s that the <see cref="User"/> is last <see cref="AccountRole.GroupManager"/> of.
        /// </summary>
        public IEnumerable<DeleteUserLastGroupManagerItemViewModel> Groups { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is last <see cref="AccountRole.GroupManager"/> of any <see cref="Group"/>(s).
        /// </summary>
        /// <returns>Value indicating whether the <see cref="User"/> is last <see cref="AccountRole.GroupManager"/> of any <see cref="Group"/>(s)</returns>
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
        public DeleteUserRequestType RequestType => DeleteUserRequestType.LastGroupManager;

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; set; }
    }
}