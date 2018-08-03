using System;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="AgendaAction"/> from a <see cref="UpdateAgendaActionViewModel"/>.
    /// </summary>
    public class UpdateAgendaActionDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="AgendaAction"/> entities.
        /// </summary>
        private readonly AgendaActionService _agendaActionService;

        /// <summary>
        /// Service for interaction with <see cref="AgendaAgendaItem"/> entities.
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
        private UpdateAgendaActionViewModel _viewModel;

        /// <summary>
        /// Domain model being built.
        /// </summary>
        private AgendaAction _agendaAction;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaActionDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityMembersHelper">Helper for determining the <see cref="Releasability"/> from the view model.</param>
        /// <param name="agendaAgendaItemService">Service for interaction with <see cref="AgendaAgendaItem"/> entities.</param>
        public UpdateAgendaActionDomainModelBuilder(
            UnitOfWork unitOfWork,
            IClassificationService classificationService,
            ReleasabilityMembersHelper releasabilityMembersHelper,
            AgendaAgendaItemService agendaAgendaItemService)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _agendaActionService = new AgendaActionService(unitOfWork);
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null.");
            _releasabilityMembersHelper = releasabilityMembersHelper
                ?? throw new ArgumentNullException(nameof(releasabilityMembersHelper), "Cannot be null.");
            _agendaAgendaItemService = agendaAgendaItemService
                ?? throw new ArgumentNullException(nameof(agendaAgendaItemService), "Cannot be null.");
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateAgendaActionViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public UpdateAgendaActionDomainModelBuilder SetViewModel(UpdateAgendaActionViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Updated <see cref="AgendaAction"/>.</returns>
        public AgendaAction Build()
        {
            Validate();

            _agendaAction = _agendaActionService.Get(_viewModel.Id);
            _agendaAction.Description = _viewModel.Description;

            if (_viewModel.UseMeetingsSecurityClassification)
            {
                _agendaAction.InheritMeetingsSecurity = true;

                var classification = _agendaAction.Classification;
                var releasability = _agendaAction.Releasability;

                _agendaAction.Classification = null;
                _agendaAction.Releasability = null;
            }
            else
            {
                _agendaAction.InheritMeetingsSecurity = false;
                _agendaAction.Classification = _classificationService.Get(_viewModel.Classification.ClassificationId.Value);
                _agendaAction.Releasability = _releasabilityMembersHelper
                .DetermineReleasabilityFromViewModel(_viewModel.Releasability.ReleasabilityId, _viewModel.Releasability.OriginatorsChoiceMembers);
            }

            return _agendaAction;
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