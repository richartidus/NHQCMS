using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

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
        /// <param name="deleteUserLastGroupManagerRequest">The domain level model to initialize the view model with.</param>
        public DeleteUserLastGroupManagerViewModel(DeleteUserLastGroupManagerRequest deleteUserLastGroupManagerRequest)
        {
            if (deleteUserLastGroupManagerRequest == null)
            {
                throw new ArgumentNullException(nameof(deleteUserLastGroupManagerRequest), "Cannot be null");
            }

            UserId = deleteUserLastGroupManagerRequest.UserId;
            Groups = deleteUserLastGroupManagerRequest.GroupsUserIsLastGroupManagerOf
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
        /// Gets or sets the groups that the <see cref="User"/> is last group manager of.
        /// </summary>
        public IEnumerable<DeleteUserLastGroupManagerItemViewModel> Groups { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is last group manager of any <see cref="Group"/>(s).
        /// </summary>
        /// <returns>Value indicating whether the <see cref="User"/> is last group manager of any <see cref="Group"/>(s)</returns>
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