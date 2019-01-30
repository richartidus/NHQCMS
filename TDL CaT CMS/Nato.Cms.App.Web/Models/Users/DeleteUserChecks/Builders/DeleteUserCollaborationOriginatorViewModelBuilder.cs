using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.
    /// </summary>
    public class DeleteUserCollaborationOriginatorViewModelBuilder : IDeleteUserCollaborationOriginatorViewModelBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="DocumentCollaboration"/> entities.
        /// </summary>
        private readonly IDocumentCollaborationService _collaborationService;

        /// <summary>
        /// The domain model to build the <see cref="DeleteUserCollaborationOriginatorViewModel"/>.
        /// </summary>
        private DeleteUserCollaborationOriginatorRequest _domainModel;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCollaborationOriginatorViewModelBuilder"/> class.
        /// </summary>
        /// <param name="documentCollaborationService">Service for interaction with <see cref="DocumentCollaboration"/> entities.</param>
        public DeleteUserCollaborationOriginatorViewModelBuilder(IDocumentCollaborationService documentCollaborationService)
        {
            _collaborationService = documentCollaborationService
                ?? throw new ArgumentNullException(nameof(documentCollaborationService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserCollaborationOriginatorViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserCollaborationOriginatorViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserCollaborationOriginatorRequest"/> to initialize the <see cref="DeleteUserCollaborationOriginatorViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserCollaborationOriginatorRequest"/> to initialize the <see cref="DeleteUserCollaborationOriginatorViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserCollaborationOriginatorViewModelBuilder SetDomainModel(
            DeleteUserCollaborationOriginatorRequest domainModel)
        {
            _domainModel = domainModel;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserCollaborationOriginatorViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserCollaborationOriginatorViewModel"/>.</returns>
        public DeleteUserCollaborationOriginatorViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserCollaborationOriginatorViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserCollaborationOriginatorViewModel()
                {
                    UserId = _user.Id,
                    Collaborations = _collaborationService.GetAll()
                        .Where(collaboration => collaboration.OriginatorUser.Id == _user.Id)
                        .Select(collaboration => new DeleteUserCollaborationOriginatorItemViewModel(collaboration))
                };
            }
            else
            {
                viewModel = new DeleteUserCollaborationOriginatorViewModel(_domainModel);
            }

            return viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException($"{nameof(SetUser)} not called", nameof(_user));
            }
        }
    }
}