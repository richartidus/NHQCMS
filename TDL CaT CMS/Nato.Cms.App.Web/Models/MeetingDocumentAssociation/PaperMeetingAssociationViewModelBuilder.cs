using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.MeetingDocumentAssociation
{
    /// <summary>
    /// Builder for constructing a <see cref="PaperMeetingAssociationViewModel"/>.
    /// </summary>
    public class PaperMeetingAssociationViewModelBuilder : NewPaperViewModelFactory
    {
        /// <summary>
        /// Service for interaction with <see cref="DocumentOwner"/>.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _documentOwnerService;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaperMeetingAssociationViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">Current user that is constructing the view model.</param>
        /// <param name="group">Group that the view model is for.</param>
        /// <param name="documentOwnerService">Service for interaction with <see cref="DocumentOwner"/>.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for building a <see cref="ClassificationEditorModel"/></param>
        public PaperMeetingAssociationViewModelBuilder(
            UnitOfWork unitOfWork,
            User currentUser,
            Group group,
            DocumentOwnerService<DocumentOwner> documentOwnerService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(unitOfWork, currentUser, group, releasabilityEditorModelBuilder, classificationEditorModelBuilder)
        {
            _documentOwnerService = documentOwnerService;
        }

        /// <summary>
        /// Set the <see cref="PaperDocumentType"/> of the builder.
        /// </summary>
        /// <param name="paperDocumentType">The <see cref="PaperDocumentType"/> to set for the builder.</param>
        /// <returns>Builder containing the <see cref="PaperDocumentType"/> set.</returns>
        public PaperMeetingAssociationViewModelBuilder WithPaperType(PaperDocumentType paperDocumentType)
        {
            PaperType = paperDocumentType;
            return this;
        }

        /// <summary>
        /// Builds a new paper view model.
        /// </summary>
        /// <returns>View model to be used in.</returns>
        public new PaperMeetingAssociationViewModel Build()
        {
            Validate();

            var capabilityTeamDocumentViewModelFactory =
                new NewCapabilityTeamDocumentViewModelFactory<PaperMeetingAssociationViewModel>(
                    UnitOfWork,
                    CurrentUser,
                    SourceGroup,
                    ReleasabilityEditorModelBuilder,
                    ClassificationEditorModelBuilder);

            // Retrieve the base capability team build of the view model.
            var viewModel = capabilityTeamDocumentViewModelFactory.Build();

            viewModel.AssociationDetails.Meetings = ConstructMeetingSelectList();
            viewModel.CreateTemplate = false;
            viewModel.PaperDocumentTypeId = PaperType.Id;
            viewModel.PaperTypeAbbreviation = PaperType.PaperTypeAbbreviaton;
            viewModel.AssociationDetails.AutoGenerateSequenceNumber = true;
            viewModel.AssociationDetails.SelectedSequenceNumber = 1;
            viewModel.DocumentOwnerList = new SelectList(_documentOwnerService.GetAll().ToList().OrderBy(o => o.GetType().Name).ThenBy(o => o.Name), "Id", "Name");
            viewModel.DocumentOwnerId = CurrentUser.GetDocumentOwner(SourceGroup).Id;
            return viewModel;
        }

        /// <summary>
        /// Construct the <see cref="SelectList"/> for <see cref="Meeting"/> entities that are of the state
        /// <see cref="MeetingStatus.Closed"/>.
        /// </summary>
        /// <returns>Select List containing </returns>
        private SelectList ConstructMeetingSelectList()
        {
            var meetings = SourceGroup.GetPreviousMeetings()
                .OrderByDescending(meeting => meeting.End)
                .Select(meeting => new { Id = meeting.Id, Name = meeting.ToString() });
            return new SelectList(meetings, "Id", "Name");
        }

        /// <summary>
        /// Validate that the builder is in a state to build.
        /// </summary>
        /// <exception cref="BuilderException">Thrown if the builder is in an invalid state.</exception>
        private void Validate()
        {
            if (PaperType == null)
            {
                throw new BuilderException("Paper Type cannot be null.", nameof(PaperType));
            }
        }
    }
}