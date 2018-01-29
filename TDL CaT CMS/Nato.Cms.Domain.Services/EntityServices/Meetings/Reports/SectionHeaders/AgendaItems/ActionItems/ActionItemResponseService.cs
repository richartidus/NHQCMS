using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems
{
    /// <summary>
    /// Service for working with <see cref="ActionItemResponse"/>.
    /// </summary>
    public class ActionItemResponseService : BaseDbEntityService<ActionItemResponse>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemResponseService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public ActionItemResponseService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes an <see cref="ActionItemResponse"/> from the data store.
        /// </summary>
        /// <param name="actionItemResponse">Action item response to delete.</param>
        public void Delete(ActionItemResponse actionItemResponse)
        {
            if (actionItemResponse == null)
            {
                throw new ArgumentNullException(nameof(actionItemResponse));
            }

            Repository.Delete(actionItemResponse.Id);
        }
    }
}
