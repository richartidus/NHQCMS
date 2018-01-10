using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Service for working with <see cref="BaseActionItem"/>.
    /// </summary>
    public class ActionItemStatusService : BaseDbEntityService<BaseActionItem>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AgendaActionItemService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public ActionItemStatusService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes an <see cref="BaseActionItem"/> from the data store.
        /// </summary>
        /// <param name="agendaActionItem">Item to delete.</param>
        public void DeleteResponse(BaseActionItem agendaActionItem, ActionItemResponse actionItemResponse)
        {
            Repository.Delete(agendaActionItem.Id);
        }
    }
}
