using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserDocumentReviewerRequest"/>.
    /// </summary>
    public class DeleteUserDocumentReviewerRequestBuilder : IDeleteUserDocumentReviewerRequestBuilder
    {
        /// <summary>
        /// Service for interacting with <see cref="DgwmWorkflowReviewLine"/> entities.
        /// </summary>
        private readonly IDgwmWorkflowReviewLineService _workflowReviewLineService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserDocumentReviewerRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentReviewerRequestBuilder"/> class.
        /// </summary>
        /// <param name="workflowReviewLineService">Service for interaction with <see cref="DgwmWorkflowReviewLine"/> entities.</param>
        public DeleteUserDocumentReviewerRequestBuilder(
            IDgwmWorkflowReviewLineService workflowReviewLineService)
        {
            _workflowReviewLineService = workflowReviewLineService
                ?? throw new ArgumentNullException(nameof(workflowReviewLineService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserDocumentReviewerRequest"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentReviewerRequest"/> for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserDocumentReviewerRequestBuilder SetUser(User user)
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
                ReviewLines = GetReviewerLines()
            };
        }

        /// <summary>
        /// Method for getting all the <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="User"/> is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.
        /// </summary>
        /// <returns>All the <see cref="DgwmWorkflowReviewLine"/>(s) where the <see cref="User"/> being deleted is a <see cref="DgwmWorkflowReviewLine.Reviewer"/>.</returns>
        private IEnumerable<DgwmWorkflowReviewLine> GetReviewerLines()
        {
            var reviewerLines = _workflowReviewLineService.GetDgwmWorkflowReviewLinesForReviewer(_user)
                .Where(reviewLine => reviewLine.Workflow.State != DgwmWorkflowState.Closed);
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
