using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Record.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="RecordAgendaItem"/> from a <see cref="UpdateRecordAgendaItemViewModel"/>.
    /// </summary>
    public class UpdateRecordAgendaItemDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="RecordAgendaItem"/> entities.
        /// </summary>
        private readonly RecordAgendaItemService _recordAgendaItemService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private UpdateRecordAgendaItemViewModel _viewModel;

        /// <summary>
        /// Domain model being built.
        /// </summary>
        private RecordAgendaItem _recordAgendaItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordAgendaItemDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public UpdateRecordAgendaItemDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _recordAgendaItemService = new RecordAgendaItemService(unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateRecordAgendaItemViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public UpdateRecordAgendaItemDomainModelBuilder SetViewModel(UpdateRecordAgendaItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Updated <see cref="RecordAgendaItem"/>.</returns>
        public RecordAgendaItem Build()
        {
            Validate();

            _recordAgendaItem = _recordAgendaItemService.Get(_viewModel.Id);
            _recordAgendaItem.Name = _viewModel.Name;
            _recordAgendaItem.State = _viewModel.State;

            return _recordAgendaItem;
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