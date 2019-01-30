using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - Last group manager check.
    /// </summary>
    public class DeleteUserLastGroupManagerViewModel : BaseDeleteUserChecksModel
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
        public override bool CanBeDeleted => Groups == null
                    || Groups.Any() == false;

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