using System;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices.RecordActionItemServices
{
    /// <summary>
    /// Service for working with <see cref="RecordActionItem"/>.
    /// </summary>
    public class RecordActionItemService : IRecordActionItemService
    {
        /// <summary>
        /// Repository for access to <see cref="RecordActionItem"/> entities.
        /// </summary>
        private readonly GenericRepository<RecordActionItem> _recordActionItemRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public RecordActionItemService(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _recordActionItemRepository = unitOfWork.GetRepository<RecordActionItem>();
        }

        /// <summary>
        /// Saves an <see cref="RecordActionItem"/> to the repository.
        /// </summary>
        /// <param name="actionItem">The item to save.</param>
        public void Save(RecordActionItem actionItem)
        {
            if (actionItem == null)
            {
                throw new ArgumentNullException(nameof(actionItem));
            }

            _recordActionItemRepository.Save(actionItem);
        }
    }
}
