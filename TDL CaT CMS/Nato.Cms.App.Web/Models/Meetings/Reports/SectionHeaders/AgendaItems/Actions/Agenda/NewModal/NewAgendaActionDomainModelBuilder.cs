using System;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Services.MeetingServices.Interface;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="AgendaAction"/> from a <see cref="NewAgendaActionViewModel"/>.
    /// </summary>
    public class NewAgendaActionDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="AgendaItem"/> entities.
        /// </summary>
        private readonly AgendaAgendaItemService _agendaAgendaItemService;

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
        private NewAgendaActionViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaActionDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityMembersHelper">Helper for determining the <see cref="Releasability"/> from the view model.</param>
        public NewAgendaActionDomainModelBuilder(
            UnitOfWork unitOfWork,
            IClassificationService classificationService,
            ReleasabilityMembersHelper releasabilityMembersHelper)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _agendaAgendaItemService = new AgendaAgendaItemService(unitOfWork);
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null.");
            _releasabilityMembersHelper = releasabilityMembersHelper
                ?? throw new ArgumentNullException(nameof(releasabilityMembersHelper), "Cannot be null.");
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="NewAgendaActionViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewAgendaActionDomainModelBuilder SetViewModel(NewAgendaActionViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="AgendaAction"/>.</returns>
        public AgendaAction Build()
        {
            Validate();

            // Get the AgendaAgendaItem that the action will be raised against.
            var agendaAgendaItemRaisingAgainst = _agendaAgendaItemService.Get(_viewModel.AgendaItemId);

            var agendaAction = new AgendaAction
            {
                AgendaAgendaItem = agendaAgendaItemRaisingAgainst,
                Position = agendaAgendaItemRaisingAgainst.GetNextActionPosition(),
                Description = _viewModel.Description,
                MeetingRaisedAt = agendaAgendaItemRaisingAgainst.AgendaSectionHeader.Agenda.Meeting
            };

            if (_viewModel.UseMeetingsSecurityClassification)
            {
                agendaAction.InheritMeetingsSecurity = true;
            }
            else
            {
                agendaAction.InheritMeetingsSecurity = false;
                agendaAction.Classification = _classificationService.Get(_viewModel.Classification.ClassificationId.Value);
                agendaAction.Releasability = _releasabilityMembersHelper
                    .DetermineReleasabilityFromViewModel(_viewModel.Releasability.ReleasabilityId, _viewModel.Releasability.OriginatorsChoiceMembers);
            }

            return agendaAction;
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