using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Record.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="RecordSectionHeader"/> from a <see cref="UpdateRecordSectionHeaderViewModel"/>.
    /// </summary>
    public class UpdateRecordSectionHeaderDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="RecordSectionHeader"/> entities.
        /// </summary>
        private readonly RecordSectionHeaderService _recordSectionHeaderService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private UpdateRecordSectionHeaderViewModel _viewModel;

        /// <summary>
        /// Domain model being built.
        /// </summary>
        private RecordSectionHeader _recordSectionHeader;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordSectionHeaderDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public UpdateRecordSectionHeaderDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _recordSectionHeaderService = new RecordSectionHeaderService(unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateRecordSectionHeaderViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public UpdateRecordSectionHeaderDomainModelBuilder SetViewModel(UpdateRecordSectionHeaderViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Updated <see cref="RecordSectionHeader"/>.</returns>
        public RecordSectionHeader Build()
        {
            Validate();

            _recordSectionHeader = _recordSectionHeaderService.Get(_viewModel.Id);
            _recordSectionHeader.Name = _viewModel.Name;

            return _recordSectionHeader;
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