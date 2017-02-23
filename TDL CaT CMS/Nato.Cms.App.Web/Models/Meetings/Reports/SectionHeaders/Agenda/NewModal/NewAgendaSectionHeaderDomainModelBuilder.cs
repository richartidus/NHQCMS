using System;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.NewModal;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Agenda.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="AgendaAgendaItem"/> from a <see cref="NewAgendaAgendaItemViewModel"/>.
    /// </summary>
    public class NewAgendaSectionHeaderDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="Agenda"/> entities.
        /// </summary>
        private readonly AgendaService _agendaService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private NewAgendaSectionHeaderViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaSectionHeaderDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewAgendaSectionHeaderDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _agendaService = new AgendaService(unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="NewAgendaSectionHeaderViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewAgendaSectionHeaderDomainModelBuilder SetViewModel(NewAgendaSectionHeaderViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="AgendaSectionHeader"/>.</returns>
        public AgendaSectionHeader Build()
        {
            Validate();

            // Get the Agenda that the header will be on.
            var agendaCreatingOn = _agendaService.Get(_viewModel.AgendaId);

            return new AgendaSectionHeader
            {
                Agenda = agendaCreatingOn,
                Position = agendaCreatingOn.GetNextSectionHeaderPosition(),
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