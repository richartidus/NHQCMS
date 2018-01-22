using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.MeetingDocumentAssociation
{
    /// <summary>
    /// Builder for constructing a <see cref="ChangeProposalMeetingAssociationViewModel"/>.
    /// </summary>
    public class ChangeProposalAssociationViewModelBuilder : NewChangeProposalViewModelFactory
    {
        /// <summary>
        /// Owner service to collect all owners possable."/>.
        /// </summary>
        private readonly DocumentOwnerService<DocumentOwner> _ownerService;

        /// <summary>
        /// View model factory for constructing a <see cref="ChangeProposalMeetingAssociationViewModel"/>.
        /// </summary>
        private NewCapabilityTeamDocumentViewModelFactory<ChangeProposalMeetingAssociationViewModel> _viewModelFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalAssociationViewModelBuilder"/> class.
        /// </summary>
        /// /// <param name="ownerService"></param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="currentUser">The current user that is building the view model.</param>
        /// <param name="group">Group to construct the view model.</param>
        
        public ChangeProposalAssociationViewModelBuilder(DocumentOwnerService<DocumentOwner> ownerService, UnitOfWork unitOfWork, User currentUser, Group group)
            : base(unitOfWork, currentUser, group)
        {
            _ownerService = ownerService;
            _viewModelFactory = new NewCapabilityTeamDocumentViewModelFactory<ChangeProposalMeetingAssociationViewModel>(unitOfWork, currentUser, group);
        }

        /// <summary>
        /// Construct a new <see cref="ChangeProposalMeetingAssociationViewModel"/>.
        /// </summary>
        /// <returns>Constructed <see cref="ChangeProposalMeetingAssociationViewModel"/>.</returns>
        public new ChangeProposalMeetingAssociationViewModel Build()
        {
            var capabilityTeamDocumentViewModelFactory =
                new NewCapabilityTeamDocumentViewModelFactory<ChangeProposalMeetingAssociationViewModel>(UnitOfWork, CurrentUser, SourceGroup);

            var viewModel = capabilityTeamDocumentViewModelFactory.Build();

            viewModel.AssociationDetails.Meetings = ConstructMeetingSelectList();
            viewModel.CreateTemplate = false;
            viewModel.AssociationDetails.AutoGenerateSequenceNumber = true;
            viewModel.AssociationDetails.SelectedSequenceNumber = 1;
            viewModel.ExistingMultiLinkNumbers = GetExistingMultiLinkNumbersSelectList();
            viewModel.ConfigurationItems = GetConfigurationItemsSelectList();
            viewModel.DocumentOwnerList = new SelectList(_ownerService.GetAll().ToList().OrderBy(o => o.GetType().Name).ThenBy(o => o.Name), "Id", "Name");
            viewModel.DocumentOwner = CurrentUser.AssociatedBody.Id;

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
    }
}