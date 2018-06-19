using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.App.Web.Builders.Collaborations
{
    /// <summary>
    /// Builder for building a <see cref="CollaborationHistoryItemViewModel"/>.
    /// </summary>
    public class CollaborationHistoryItemViewModelBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="DocumentCollaboration"/> entities.
        /// </summary>
        private readonly IDocumentCollaborationService _collaborationService;

        /// <summary>
        /// The <see cref="DocumentCollaboration"/> to build the view model with.
        /// </summary>
        private DocumentCollaboration _collaboration;

        /// <summary>
        /// The <see cref="User"/> to get collaboration history viewing permissions for.
        /// </summary>
        private User _currentUser;

        /// <summary>
        /// Property for finding out whether the current user can view the collaboration history or not.
        /// </summary>
        private bool _canViewHistory;

        /// <summary>
        /// Initializes a new instance of the <see cref="CollaborationHistoryItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="collaborationService">Service for interaction with <see cref="DocumentCollaboration"/> entities.</param>
        public CollaborationHistoryItemViewModelBuilder(
            IDocumentCollaborationService collaborationService)
        {
            _collaborationService = collaborationService
                ?? throw new ArgumentNullException($"{nameof(collaborationService)} cannot be null.");
        }

        /// <summary>
        /// Build method for building a <see cref="CollaborationHistoryItemViewModel"/>.
        /// </summary>
        /// <returns>A <see cref="CollaborationHistoryItemViewModel"/>.</returns>
        public CollaborationHistoryItemViewModel Build()
        {
            Validate();
            GetViewingPermission();
            var viewModel = new CollaborationHistoryItemViewModel(_collaboration);
            viewModel.CanViewCollaborationHistory = _canViewHistory;

            return viewModel;
        }

        /// <summary>
        /// Method for setting the <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="collaboration">The collaboration to set.</param>
        /// <returns>This builder.</returns>
        public CollaborationHistoryItemViewModelBuilder SetCollaboration(DocumentCollaboration collaboration)
        {
            _collaboration = collaboration
                ?? throw new ArgumentNullException($"{nameof(collaboration)} cannot be null.");
            return this;
        }


        /// <summary>
        /// Method for setting the current <see cref="User"/>.
        /// </summary>
        /// <param name="user">The current <see cref="User"/>.</param>
        /// <returns>This builder.</returns>
        public CollaborationHistoryItemViewModelBuilder SetCurrentUser(User user)
        {
            _currentUser = user
                ?? throw new ArgumentNullException($"{nameof(user)} cannot be null.");

            return this;
        }

        /// <summary>
        /// Gets the collaboration for the document Id passed in if one exists.
        /// </summary>
        /// <param name="id">The Id of the document revision to find the collaboration for.</param>
        /// <returns>This builder.</returns>
        public CollaborationHistoryItemViewModelBuilder GetCollaboration(int id)
        {
            _collaboration = _collaborationService.GetAll()
                .Where(c => c.Revision.Id == id)
                .Distinct()
                .FirstOrDefault();

            return this;
        }

        /// <summary>
        /// Method for getting and setting the viewing permission of the document collaboration history.
        /// </summary>
        /// <returns>This builder.</returns>
        private CollaborationHistoryItemViewModelBuilder GetViewingPermission()
        {
            if (_collaboration.OriginatorUser.Id == _currentUser.Id)
            {
                _canViewHistory = true;
            }

            foreach (var collaborator in _collaboration.Collaborators)
            {
                if (_currentUser.Id == collaborator.User.Id)
                {
                    _canViewHistory = true;
                }
            }

            return this;
        }

        /// <summary>
        /// Method for validating this builders properties.
        /// </summary>
        private void Validate()
        {
            if (_collaboration == null)
            {
                throw new ArgumentNullException($"{nameof(_collaboration)} has not been set or {nameof(SetCollaboration)} not called.");
            }

            if (_currentUser == null)
            {
                throw new ArgumentNullException($"{nameof(_currentUser)} has not been set or {nameof(SetCurrentUser)} not called.");
            }
        }
    }
}