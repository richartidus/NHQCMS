using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models.MeetingDocumentAssociation
{
    /// <summary>
    /// Builder for constructing a <see cref="PaperMeetingAssociationViewModel"/>.
    /// </summary>
    public class PaperMeetingAssociationViewModelBuilder : NewPaperViewModelFactory
    {
        /// <summary>
        /// View model factory for constructing a <see cref="PaperMeetingAssociationViewModel"/>.
        /// </summary>
         private NewCapabilityTeamDocumentViewModelFactory<PaperMeetingAssociationViewModel> _viewModelFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaperMeetingAssociationViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">Current user that is constructing the view model.</param>
        /// <param name="group">Group that the view model is for.</param>
        public PaperMeetingAssociationViewModelBuilder(UnitOfWork unitOfWork, User currentUser, Group group)
            : base(unitOfWork, currentUser, group)
        {
            _viewModelFactory = new NewCapabilityTeamDocumentViewModelFactory<PaperMeetingAssociationViewModel>(unitOfWork, currentUser, group);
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
                new NewCapabilityTeamDocumentViewModelFactory<PaperMeetingAssociationViewModel>(UnitOfWork, CurrentUser, SourceGroup);

            // Retrieve the base capability team build of the view model.
            var viewModel = capabilityTeamDocumentViewModelFactory.Build();

            // Add Paper Document Association specific properties to it.
            viewModel.DocumentNumberPrefix = GetDocumentNumberPrefix();
            viewModel.TemplateTypes = WebEnumHelper.GetSelectListWithOnlyAttributes<TemplateType>(typeof(ShowOnNewPartialAttribute));
            viewModel.Meetings = ConstructMeetingSelectList();

            return viewModel;
        }

        /// <summary>
        /// Construct the <see cref="SelectList"/> for <see cref="Meeting"/> entities that are of the state
        /// <see cref="MeetingStatus.Closed"/>.
        /// </summary>
        /// <returns>Select List containing </returns>
        private SelectList ConstructMeetingSelectList()
        {
            var meetings = SourceGroup.Meetings
                .Where(meeting => meeting.Status == MeetingStatus.Closed)
                .OrderByDescending(meeting => meeting.Start)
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

        /// <summary>
        /// Gets the document number prefix for the paper
        /// </summary>
        /// <returns>Document Number prefix</returns>
        private string GetDocumentNumberPrefix()
        {
            var numberGenerator = new PaperNumberGenerator(UnitOfWork);
            numberGenerator.SetPaperType(PaperType)
                .SetOriginator(CurrentUser.GetParticipatingEntity())
                .SetMeeting(SourceGroup.Meetings.First());

            return string.Format("{0}-", numberGenerator.GetNumber());
        }
    }
}