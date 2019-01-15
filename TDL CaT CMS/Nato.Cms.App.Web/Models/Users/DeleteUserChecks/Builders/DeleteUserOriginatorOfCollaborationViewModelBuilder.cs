using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.
    /// </summary>
    public class DeleteUserOriginatorOfCollaborationViewModelBuilder : IDeleteUserOriginatorOfCollaborationViewModelBuilder
    {
        private readonly IDeleteUserOriginatorOfCollaborationValidator _validator;

        /// <summary>
        /// Service for interaction with <see cref="DocumentCollaboration"/> entities.
        /// </summary>
        private readonly IDocumentCollaborationService _collaborationService;

        /// <summary>
        /// The domain model to build the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/>.
        /// </summary>
        private DeleteUserOriginatorOfCollaborationRequest _domainModel;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserOriginatorOfCollaborationViewModelBuilder"/> class.
        /// </summary>
        /// <param name="documentCollaborationService">Service for interaction with <see cref="DocumentCollaboration"/> entities.</param>
        /// <param name="originatorOfCollaborationValidator">The validator to get the check details from.</param>
        public DeleteUserOriginatorOfCollaborationViewModelBuilder(
            IDocumentCollaborationService documentCollaborationService,
            IDeleteUserOriginatorOfCollaborationValidator originatorOfCollaborationValidator)
        {
            _collaborationService = documentCollaborationService
                ?? throw new ArgumentNullException(nameof(documentCollaborationService), "Cannot be null");
            _validator = originatorOfCollaborationValidator
                ?? throw new ArgumentNullException(nameof(originatorOfCollaborationValidator), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/> for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserOriginatorOfCollaborationViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserOriginatorOfCollaborationRequest"/> to build the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/> with.
        /// </summary>
        /// <param name="deleteUserOriginatorOfCollaborationRequest">The domain model.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserOriginatorOfCollaborationViewModelBuilder SetDomainModel(
            DeleteUserOriginatorOfCollaborationRequest deleteUserOriginatorOfCollaborationRequest)
        {
            _domainModel = deleteUserOriginatorOfCollaborationRequest;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserOriginatorOfCollaborationViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserOriginatorOfCollaborationViewModel"/>.</returns>
        public DeleteUserOriginatorOfCollaborationViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserOriginatorOfCollaborationViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserOriginatorOfCollaborationViewModel()
                {
                    UserId = _user.Id
                };

                if (_validator.CanBeDeleted(_user) == false)
                {
                    viewModel.Collaborations = _collaborationService.GetAll()
                        .Where(collaboration => collaboration.OriginatorUser.Id == _user.Id)
                        .Select(collaboration => new DeleteUserOriginatorOfCollaborationItemViewModel(collaboration));
                }
            }
            else
            {
                viewModel = new DeleteUserOriginatorOfCollaborationViewModel(_domainModel)
                {
                    UserId = _user.Id
                };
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