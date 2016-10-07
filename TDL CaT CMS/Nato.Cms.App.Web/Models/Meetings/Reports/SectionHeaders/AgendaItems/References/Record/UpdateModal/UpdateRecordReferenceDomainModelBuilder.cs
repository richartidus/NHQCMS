using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="RecordReference"/> from a <see cref="UpdateRecordReferenceViewModel"/>.
    /// </summary>
    public class UpdateRecordReferenceDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="RecordReference"/> entities.
        /// </summary>
        private readonly RecordReferenceService _recordReferenceService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private UpdateRecordReferenceViewModel _viewModel;

        /// <summary>
        /// Domain model being built.
        /// </summary>
        private RecordReference _recordReference;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordReferenceDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public UpdateRecordReferenceDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _recordReferenceService = new RecordReferenceService(unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateRecordReferenceViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public UpdateRecordReferenceDomainModelBuilder SetViewModel(UpdateRecordReferenceViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Updated <see cref="RecordReference"/>.</returns>
        public RecordReference Build()
        {
            Validate();

            _recordReference = _recordReferenceService.Get(_viewModel.Id);
            _recordReference.State = _viewModel.State;

            return _recordReference;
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