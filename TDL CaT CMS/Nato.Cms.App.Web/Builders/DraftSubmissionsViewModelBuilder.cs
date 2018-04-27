using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.DraftSubmissions;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Builders
{
    /// <summary>
    /// Builder for the <see cref="DraftSubmissionsViewModel"/>.
    /// </summary>
    public class DraftSubmissionsViewModelBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// The user to retrieve the <see cref="DraftSubmissionsViewModel.YourDraftImsSubmissions"/> submissions for.
        /// /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DraftSubmissionsViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public DraftSubmissionsViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Provide the user that the <see cref="DraftSubmissionsViewModel.YourDraftImsSubmissions"/> submissions should be retrieved for.
        /// </summary>
        /// <param name="user">User to retrieve <see cref="DraftSubmissionsViewModel.YourDraftImsSubmissions"/> submissions for.</param>
        /// <returns>Builder with the user specified for the <see cref="DraftSubmissionsViewModel.YourDraftImsSubmissions"/> submissions.</returns>
        public DraftSubmissionsViewModelBuilder WithUser(User user)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            }

            _user = user;

            return this;
        }

        /// <summary>
        /// Build the view model.
        /// </summary>
        /// <returns>View model containing the draft submissions for the current user.</returns>
        public DraftSubmissionsViewModel Build()
        {
            Validate();

            var viewModel = new DraftSubmissionsViewModel();
            viewModel.ShowDraftImsSubmissions = _user.IsNatoSupportStaff();
            viewModel.GroupDraftSubmissions = GetGroupDraftSubmissions();
            viewModel.YourDraftImsSubmissions = GetYourDraftImsSubmissions();
            viewModel.OtherDraftImsSubmissions = GetOtherDraftImsSubmissions();

            return viewModel;
        }

        /// <summary>
        /// Retrieve all draft or under review Group documents.
        /// </summary>
        /// <returns>All draft or under review Group documents.</returns>
        private IEnumerable<Document> GetGroupDraftSubmissions()
        {
            var userGroups = _user.GetActiveGroups();

            var draftSubmissions = _unitOfWork.GetRepository<Document>()
                .Get()
                .Where(document =>
                    userGroups.Any(group => group.Id == document.Group.Id) &&
                    document.Originator.Id == _user.GetDocumentOwner(document.Group).Id &&
                    document.Revisions.Any(revision => revision.Status.IsDraft()));

            return draftSubmissions;
        }

        /// <summary>
        /// Retrieve the <see cref="DraftSubmissionsViewModel.YourDraftImsSubmissions"/> submissions for the view model.
        /// </summary>
        /// <returns>Draft submissions for the user.</returns>
        private IEnumerable<ImsDocument> GetYourDraftImsSubmissions()
        {
            var draftSubmissions = GetDraftSubmissions()
                .Where(ims => ims.OriginatingUser.Id == _user.Id);

            return draftSubmissions;
        }

        /// <summary>
        /// Retrieve the <see cref="DraftSubmissionsViewModel.OtherDraftImsSubmissions"/> submissions for the view model.
        /// </summary>
        /// <returns>Draft submissions for the other NHQ3CS users.</returns>
        private IEnumerable<ImsDocument> GetOtherDraftImsSubmissions()
        {
            var draftSubmissions = GetDraftSubmissions()
                .Where(ims => ims.OriginatingUser.Id != _user.Id);

            return draftSubmissions;
        }

        /// <summary>
        /// Retrieve all draft or under review IMS documents.
        /// </summary>
        /// <returns>All draft or under review IMS documents.</returns>
        private IEnumerable<ImsDocument> GetDraftSubmissions()
        {
            var draftSubmissions = _unitOfWork.GetRepository<ImsDocument>()
                .Get()
                .Where(ims => ims.Revisions
                    .Any(revision => revision.Status.IsDraft()));

            return draftSubmissions;
        }

        /// <summary>
        /// Validate that the builder's properties are in a state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException(
                    $"The user was null. A user must be provided, using the {nameof(DraftSubmissionsViewModelBuilder.WithUser)} method.",
                    nameof(_user));
            }
        }
    }
}