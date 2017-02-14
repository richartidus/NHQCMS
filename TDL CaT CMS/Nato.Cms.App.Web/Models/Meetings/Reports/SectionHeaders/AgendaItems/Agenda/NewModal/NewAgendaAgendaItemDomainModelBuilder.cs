using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="AgendaAgendaItem"/> from a <see cref="NewAgendaAgendaItemViewModel"/>.
    /// </summary>
    public class NewAgendaAgendaItemDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="AgendaAgendaItem"/> entities.
        /// </summary>
        private readonly AgendaSectionHeaderService _agendaSectionHeaderService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private NewAgendaAgendaItemViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaAgendaItemDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewAgendaAgendaItemDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _agendaSectionHeaderService = new AgendaSectionHeaderService(unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="NewAgendaAgendaItemViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewAgendaAgendaItemDomainModelBuilder SetViewModel(NewAgendaAgendaItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="AgendaAgendaItem"/>.</returns>
        public AgendaAgendaItem Build()
        {
            Validate();

            // Get the AgendaSectionHeader that the item will be raised against.
            var agendaSectionHeaderRaisingAgainst = _agendaSectionHeaderService.Get(_viewModel.AgendaSectionHeaderId);

            return new AgendaAgendaItem
            {
                AgendaSectionHeader = agendaSectionHeaderRaisingAgainst,
                Position = agendaSectionHeaderRaisingAgainst.GetNextAgendaItemPosition(),
                Name = _viewModel.Name
            };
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