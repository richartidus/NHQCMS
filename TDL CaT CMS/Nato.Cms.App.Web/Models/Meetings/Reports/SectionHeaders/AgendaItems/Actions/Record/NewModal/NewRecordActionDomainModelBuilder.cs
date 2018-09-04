using System;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="RecordAction"/> from a <see cref="NewRecordActionViewModel"/>.
    /// </summary>
    public class NewRecordActionDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="RecordAgendaItem"/> entities.
        /// </summary>
        private readonly RecordAgendaItemService _recordAgendaItemService;

        /// <summary>
        /// Service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        private readonly IClassificationService _classificationService;

        /// <summary>
        /// Helper for determining the <see cref="Releasability"/> from the view model.
        /// </summary>
        private readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private NewRecordActionViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordActionDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityMembersHelper">Helper for determining the <see cref="Releasability"/> from the view model.</param>
        public NewRecordActionDomainModelBuilder(
            UnitOfWork unitOfWork,
            IClassificationService classificationService,
            ReleasabilityMembersHelper releasabilityMembersHelper)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _recordAgendaItemService = new RecordAgendaItemService(unitOfWork);
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null.");
            _releasabilityMembersHelper = releasabilityMembersHelper
                ?? throw new ArgumentNullException(nameof(releasabilityMembersHelper), "Cannot be null.");
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="NewRecordActionViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewRecordActionDomainModelBuilder SetViewModel(NewRecordActionViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="RecordAction"/>.</returns>
        public RecordAction Build()
        {
            Validate();

            // Get the RecordAgendaItem that the action will be raised against.
            var recordAgendaItemRaisingAgainst = _recordAgendaItemService.Get(_viewModel.RecordAgendaItemId);

            var recordAction = new RecordAction
            {
                RecordAgendaItem = recordAgendaItemRaisingAgainst,
                Position = recordAgendaItemRaisingAgainst.GetNextActionPosition(),
                Description = _viewModel.Description,
                MeetingRaisedAt = recordAgendaItemRaisingAgainst.RecordSectionHeader.Record.Meeting
            };

            if (_viewModel.UseMeetingsSecurityClassification)
            {
                recordAction.InheritMeetingsSecurity = true;
            }
            else
            {
                recordAction.InheritMeetingsSecurity = false;
                recordAction.Classification = _classificationService.Get(_viewModel.Classification.ClassificationId.Value);
                recordAction.Releasability = _releasabilityMembersHelper
                    .DetermineReleasabilityFromViewModel(_viewModel.Releasability.ReleasabilityId, _viewModel.Releasability.OriginatorsChoiceMembers);
            }

            return recordAction;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null)
            {
                throw new BuilderException(
                    $"{nameof(SetViewModel)} not called or set to null.",
                    nameof(SetViewModel));
            }
        }
    }
}