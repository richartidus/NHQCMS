using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="AgendaAgendaItem"/> from a <see cref="UpdateAgendaAgendaItemViewModel"/>.
    /// </summary>
    public class UpdateAgendaAgendaItemDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="AgendaAgendaItem"/> entities.
        /// </summary>
        private readonly AgendaAgendaItemService _agendaAgendaItemService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private UpdateAgendaAgendaItemViewModel _viewModel;

        /// <summary>
        /// Domain model being built.
        /// </summary>
        private AgendaAgendaItem _agendaAgendaItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaAgendaItemDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public UpdateAgendaAgendaItemDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _agendaAgendaItemService = new AgendaAgendaItemService(unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateAgendaAgendaItemViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public UpdateAgendaAgendaItemDomainModelBuilder SetViewModel(UpdateAgendaAgendaItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Updated <see cref="AgendaAgendaItem"/>.</returns>
        public AgendaAgendaItem Build()
        {
            Validate();

            _agendaAgendaItem = _agendaAgendaItemService.Get(_viewModel.Id);
            _agendaAgendaItem.Name = _viewModel.Name;

            return _agendaAgendaItem;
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