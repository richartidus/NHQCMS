using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Agenda.NewModal;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Agenda.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="NewAgendaAgendaItemViewModel"/>.
    /// </summary>
    public class NewAgendaAgendaItemViewModelBuilder
    {
        /// <summary>
        /// <see cref="UnitOfWork"/> to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewAgendaAgendaItemViewModel _viewModel;

        /// <summary>
        /// <see cref="AgendaSectionHeader"/> the item is being raised against.
        /// </summary>
        private AgendaSectionHeader _agendaSectionHeader;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewAgendaAgendaItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewAgendaAgendaItemViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="AgendaSectionHeader"/> the <see cref="AgendaAgendaItem"/> is being raised against.
        /// </summary>
        /// <param name="agendaSectionHeader"><see cref="AgendaSectionHeader"/> being raised against.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the section header is optional if using <see cref="SetViewModel"/> (it will be set using the value
        /// of <see cref="NewAgendaAgendaItemViewModel.AgendaSectionHeaderId"/>).
        /// </remarks>
        public NewAgendaAgendaItemViewModelBuilder SetAgendaSectionHeader(AgendaSectionHeader agendaSectionHeader)
        {
            _agendaSectionHeader = agendaSectionHeader;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="NewAgendaAgendaItemViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public NewAgendaAgendaItemViewModelBuilder SetViewModel(NewAgendaAgendaItemViewModel viewModel)
        {
            _viewModel = viewModel;
            SetAgendaSectionHeader(_unitOfWork.GetRepository<AgendaSectionHeader>().Get(_viewModel.AgendaSectionHeaderId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="NewAgendaAgendaItemViewModel"/>.</returns>
        public NewAgendaAgendaItemViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new NewAgendaAgendaItemViewModel();
            }

            _viewModel.AgendaSectionHeaderId = _agendaSectionHeader.Id;

            return _viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_agendaSectionHeader == null)
            {
                throw new BuilderException(
                    $"{nameof(SetAgendaSectionHeader)} not called or set to null.",
                    nameof(SetAgendaSectionHeader));
            }
        }
    }
}