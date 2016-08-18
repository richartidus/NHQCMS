using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.MeetingServices.ReportServices.SectionHeaderServices.AgendaItemServices.RecordActionItemServices
{
    /// <summary>
    /// Service for working with <see cref="RecordActionItem"/>.
    /// </summary>
    public class RecordActionItemService : BaseDbEntityService<RecordActionItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public RecordActionItemService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
