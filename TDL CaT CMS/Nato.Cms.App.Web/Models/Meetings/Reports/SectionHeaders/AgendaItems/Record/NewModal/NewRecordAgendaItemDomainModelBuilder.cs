using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Record.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="RecordAgendaItem"/> from a <see cref="NewRecordAgendaItemViewModel"/>.
    /// </summary>
    public class NewRecordAgendaItemDomainModelBuilder
    {
        /// <summary>
        /// Service to use when working with <see cref="RecordAgendaItem"/> entities.
        /// </summary>
        private readonly RecordSectionHeaderService _recordSectionHeaderService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private NewRecordAgendaItemViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordAgendaItemDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewRecordAgendaItemDomainModelBuilder(UnitOfWork unitOfWork)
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
        /// <param name="viewModel"><see cref="NewRecordAgendaItemViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewRecordAgendaItemDomainModelBuilder SetViewModel(NewRecordAgendaItemViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="RecordAgendaItem"/>.</returns>
        public RecordAgendaItem Build()
        {
            Validate();

            // Get the RecordSectionHeader that the item will be raised against.
            var recordSectionHeaderRaisingAgainst = _recordSectionHeaderService.Get(_viewModel.RecordSectionHeaderId);

            return new RecordAgendaItem
            {
                RecordSectionHeader = recordSectionHeaderRaisingAgainst,
                Position = recordSectionHeaderRaisingAgainst.GetNextAgendaItemPosition(),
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