using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="RecordReference"/> from a <see cref="NewRecordReferenceViewModel"/>.
    /// </summary>
    public class NewRecordReferenceDomainModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service to use when working with <see cref="AgendaItem"/> entities.
        /// </summary>
        private readonly RecordAgendaItemService _recordAgendaItemService;

        /// <summary>
        /// View model to populate the domain model from.
        /// </summary>
        private NewRecordReferenceViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordReferenceDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewRecordReferenceDomainModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
            _recordAgendaItemService = new RecordAgendaItemService(_unitOfWork);
        }

        /// <summary>
        /// Sets the view model to populate from.
        /// </summary>
        /// <param name="viewModel"><see cref="NewRecordReferenceViewModel"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public NewRecordReferenceDomainModelBuilder SetViewModel(NewRecordReferenceViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Builds the domain model.
        /// </summary>
        /// <returns>Populated <see cref="RecordReference"/>.</returns>
        public RecordReference Build()
        {
            Validate();

            // Get the RecordAgendaItem that the reference will be raised against.
            var recordAgendaItemRaisingAgainst = _recordAgendaItemService.Get(_viewModel.RecordAgendaItemId);
            var revisionReferencing = _unitOfWork.GetRepository<Revision>().Get(_viewModel.RevisionId.Value);

            return new RecordReference
            {
                RecordAgendaItem = recordAgendaItemRaisingAgainst,
                Position = recordAgendaItemRaisingAgainst.GetNextReferencePosition(),
                Revision = revisionReferencing,
                MeetingRaisedAt = recordAgendaItemRaisingAgainst.RecordSectionHeader.Record.Meeting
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