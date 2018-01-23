using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Service for working with <see cref="AgendaActionItem"/>.
    /// </summary>
    /// <typeparam name="T">Type of <see cref="BaseActionItem"/>.</typeparam>
    public class BaseActionItemService<T> : BaseDbEntityService<T>
        where T : BaseActionItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionItemService{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public BaseActionItemService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
