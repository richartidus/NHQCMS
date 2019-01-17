using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - collabration originator panel.
    /// </summary>
    public class DeleteUserCollaborationOriginatorViewModel : BaseDeleteUserChecksModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCollaborationOriginatorViewModel"/> class.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserCollaborationOriginatorRequest"/> to initialize the <see cref="DeleteUserCollaborationOriginatorViewModel"/> with.</param>
        public DeleteUserCollaborationOriginatorViewModel(DeleteUserCollaborationOriginatorRequest domainModel)
        {
            domainModel.EnsureNotNull(nameof(domainModel));

            UserId = domainModel.UserId;
            Collaborations = domainModel.Collaborations
                .Select(collaboration => new DeleteUserCollaborationOriginatorItemViewModel(collaboration));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCollaborationOriginatorViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserCollaborationOriginatorViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="DocumentCollaboration"/>s that the <see cref="User"/> is the <see cref="DocumentCollaboration.OriginatorUser"/> for.
        /// </summary>
        public IEnumerable<DeleteUserCollaborationOriginatorItemViewModel> Collaborations { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is <see cref="DocumentCollaboration.OriginatorUser"/> of any <see cref="DocumentCollaboration"/>.
        /// </summary>
        public override bool CanBeDeleted
        {
            get
            {
                return Collaborations == null ||
                    Collaborations.Count() == 0;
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
                if (Collaborations != null &&
                    Collaborations.Any())
                {
                    returnResult = Collaborations.Count();
                }

                return returnResult;
            }
        }
    }
}