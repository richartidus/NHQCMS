using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Repositories;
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
        public UpdateAgendaActionDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _agendaActionService = new AgendaActionService(unitOfWork);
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