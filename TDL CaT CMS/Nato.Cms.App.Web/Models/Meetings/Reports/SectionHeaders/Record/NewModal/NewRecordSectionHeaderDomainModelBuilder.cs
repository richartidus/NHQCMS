using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.Record.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="RecordSectionHeader"/> from a <see cref="NewRecordSectionHeaderViewModel"/>.
    /// </summary>
    public class NewRecordSectionHeaderDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="Record"/> entities.
        /// </summary>
        private readonly RecordService _recordService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private NewRecordSectionHeaderViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordSectionHeaderDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewRecordSectionHeaderDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _recordService = new RecordService(unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="NewRecordSectionHeaderViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewRecordSectionHeaderDomainModelBuilder SetViewModel(NewRecordSectionHeaderViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="RecordSectionHeader"/>.</returns>
        public RecordSectionHeader Build()
        {
            Validate();

            // Get the Record that the header will be on.
            var recordCreatingOn = _recordService.Get(_viewModel.RecordId);

            return new RecordSectionHeader
            {
                Record = recordCreatingOn,
                Position = recordCreatingOn.GetNextSectionHeaderPosition(),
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