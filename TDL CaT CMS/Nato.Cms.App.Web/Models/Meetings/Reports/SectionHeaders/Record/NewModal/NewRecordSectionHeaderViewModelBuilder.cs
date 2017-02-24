using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Record.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="NewRecordSectionHeaderViewModel"/>.
    /// </summary>
    public class NewRecordSectionHeaderViewModelBuilder
    {
        /// <summary>
        /// <see cref="UnitOfWork"/> to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewRecordSectionHeaderViewModel _viewModel;

        /// <summary>
        /// <see cref="Record"/> the header is being created on.
        /// </summary>
        private Domain.Models.Meetings.Reports.Record _record;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordSectionHeaderViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewRecordSectionHeaderViewModelBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="Record"/> the <see cref="RecordSectionHeader"/> is being created on.
        /// </summary>
        /// <param name="record"><see cref="Record"/> being created on.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the record is optional if using <see cref="SetViewModel"/> (it will be set using the value
        /// of <see cref="NewRecordSectionHeaderViewModel.RecordId"/>).
        /// </remarks>
        public NewRecordSectionHeaderViewModelBuilder SetRecord(Domain.Models.Meetings.Reports.Record record)
        {
            _record = record;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="NewRecordSectionHeaderViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public NewRecordSectionHeaderViewModelBuilder SetViewModel(NewRecordSectionHeaderViewModel viewModel)
        {
            _viewModel = viewModel;
            SetRecord(_unitOfWork.GetRepository<Domain.Models.Meetings.Reports.Record>().Get(_viewModel.RecordId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="NewRecordSectionHeaderViewModel"/>.</returns>
        public NewRecordSectionHeaderViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new NewRecordSectionHeaderViewModel();
            }

            _viewModel.RecordId = _record.Id;

            return _viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_record == null)
            {
                throw new BuilderException(
                    $"{nameof(SetRecord)} not called or set to null.",
                    nameof(SetRecord));
            }
        }
    }
}