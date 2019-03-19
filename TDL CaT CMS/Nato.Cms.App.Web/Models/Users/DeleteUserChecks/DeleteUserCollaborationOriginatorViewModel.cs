using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - collabration originator panel.
    /// </summary>
    public class DeleteUserCollaborationOriginatorViewModel : IDeleteUserViewModel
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
        public bool CanBeDeleted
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
        public int ActionsRequired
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

        /// <summary>
        /// Gets the <see cref="DeleteUserRequestType"/> of the <see cref="IDeleteUserViewModel"/>.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.CollaborationOriginator;

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; set; }
    }
}