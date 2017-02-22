using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Record.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="NewRecordAgendaItemViewModel"/>.
    /// </summary>
    public class NewRecordAgendaItemViewModelBuilder
    {
        /// <summary>
        /// <see cref="UnitOfWork"/> to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewRecordAgendaItemViewModel _viewModel;

        /// <summary>
        /// <see cref="RecordSectionHeader"/> the item is being raised against.
        /// </summary>
        private RecordSectionHeader _recordSectionHeader;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordAgendaItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewRecordAgendaItemViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="RecordSectionHeader"/> the <see cref="RecordAgendaItem"/> is being raised against.
        /// </summary>
        /// <param name="recordSectionHeader"><see cref="RecordSectionHeader"/> being raised against.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the section header is optional if using <see cref="SetViewModel"/> (it will be set using the value
        /// of <see cref="NewRecordAgendaItemViewModel.RecordSectionHeaderId"/>).
        /// </remarks>
        public NewRecordAgendaItemViewModelBuilder SetRecordSectionHeader(RecordSectionHeader recordSectionHeader)
        {
            _recordSectionHeader = recordSectionHeader;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="NewRecordAgendaItemViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public NewRecordAgendaItemViewModelBuilder SetViewModel(NewRecordAgendaItemViewModel viewModel)
        {
            _viewModel = viewModel;
            SetRecordSectionHeader(_unitOfWork.GetRepository<RecordSectionHeader>().Get(_viewModel.RecordSectionHeaderId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="NewRecordAgendaItemViewModel"/>.</returns>
        public NewRecordAgendaItemViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new NewRecordAgendaItemViewModel();
            }

            _viewModel.RecordSectionHeaderId = _recordSectionHeader.Id;

            return _viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_recordSectionHeader == null)
            {
                throw new BuilderException(
                    $"{nameof(SetRecordSectionHeader)} not called or set to null.",
                    nameof(SetRecordSectionHeader));
            }
        }
    }
}