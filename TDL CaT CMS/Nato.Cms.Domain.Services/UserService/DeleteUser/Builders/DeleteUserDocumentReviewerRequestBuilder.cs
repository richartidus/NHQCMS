using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserDocumentReviewerRequest"/>.
    /// </summary>
    public class DeleteUserDocumentReviewerRequestBuilder : IDeleteuserDocumentReviewerRequestBuilder
    {
        /// <summary>
        /// Service for interacting with <see cref="DgwmWorkflow"/> entities.
        /// </summary>
        private readonly IDgwmWorkflowService _reviewWorkflowService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserDocumentReviewerRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentReviewerRequestBuilder"/> class.
        /// </summary>
        /// <param name="dgwmWorkflowService">Service for interacting with <see cref="DgwmWorkflow"/> entities.</param>
        public DeleteUserDocumentReviewerRequestBuilder(
            IDgwmWorkflowService dgwmWorkflowService)
        {
            _reviewWorkflowService = dgwmWorkflowService
                ?? throw new ArgumentNullException(nameof(dgwmWorkflowService), "Cannot be null");
        }


        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserDocumentReviewerRequest"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentReviewerRequest"/> for.</param>
        /// <returns>This builder.</returns>
        public IDeleteuserDocumentReviewerRequestBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentReviewerRequest"/> object.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentReviewerRequest"/> object.</returns>
        public DeleteUserDocumentReviewerRequest Build()
        {
            Validate();
            return new DeleteUserDocumentReviewerRequest()
            {
                UserId = _user.Id,
                CurrentReviewerLines = GetCurrentReviewerLines(_user),
                ReviewerLines = GetReviewerLines(_user)
            };
        }

        /// <summary>
        /// Method for getting all <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/> is current reviewer.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <returns>List of <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/> is current reviewer.</returns>
        private IEnumerable<DgwmWorkflowReviewLine> GetCurrentReviewerLines(User user)
        {
            var currentReviewerLines = _reviewWorkflowService.GetCurrentReviewerLines(user);
            return currentReviewerLines;
        }

        /// <summary>
        /// Method for getting all <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/>
        /// is part of a workflow where their decision will be needed, but they are not current reviewer.
        /// </summary>
        /// <param name="user"><see cref="User"/> to check.</param>
        /// <returns>List of <see cref="DgwmWorkflowReviewLine"/>s where given <see cref="User"/>
        /// is part of a workflow where their decision will be needed, but they are not current reviewer.</returns>
        private IEnumerable<DgwmWorkflowReviewLine> GetReviewerLines(User user)
        {
            var reviewerLines = _reviewWorkflowService.GetReviewerLines(user)
                .Where(reviewerLine => reviewerLine.Reviewer.Id != user.Id);
            return reviewerLines;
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
