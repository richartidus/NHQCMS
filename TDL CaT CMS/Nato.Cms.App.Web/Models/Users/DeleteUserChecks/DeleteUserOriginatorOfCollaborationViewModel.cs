using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - Originator of collaboration panel.
    /// </summary>
    public class DeleteUserOriginatorOfCollaborationViewModel : BaseDeleteUserChecksModel
    {
        /// <summary>
        /// Domain level request model for the <see cref="DeleteUserOriginatorOfCollaborationRequest"/>.
        /// </summary>
        private readonly DeleteUserOriginatorOfCollaborationRequest _domainModelRequest;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/> class.
        /// </summary>
        /// <param name="originatorOfCollaborationRequest">The domain model to initialize the view model with.</param>
        public DeleteUserOriginatorOfCollaborationViewModel(DeleteUserOriginatorOfCollaborationRequest originatorOfCollaborationRequest)
        {
            _domainModelRequest = originatorOfCollaborationRequest
                ?? throw new ArgumentNullException(nameof(originatorOfCollaborationRequest), "Cannot be null");

            UserId = _domainModelRequest.UserId;
            Collaborations = _domainModelRequest.Collaborations
                .Select(collaboration => new DeleteUserOriginatorOfCollaborationItemViewModel(collaboration));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserOriginatorOfCollaborationViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="DocumentCollaboration"/>s that the <see cref="User"/> is the <see cref="DocumentCollaboration.OriginatorUser"/> for.
        /// </summary>
        public IEnumerable<DeleteUserOriginatorOfCollaborationItemViewModel> Collaborations { get; set; }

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
                if (Collaborations != null)
                {
                    returnResult = Collaborations.Count();
                }

                return returnResult;
            }
        }
    }
}