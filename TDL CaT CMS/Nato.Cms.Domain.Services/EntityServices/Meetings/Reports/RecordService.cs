using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports
{
    /// <summary>
    /// Service for working with <see cref="Record"/>.
    /// </summary>
    public class RecordService : BaseDbEntityService<Record>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public RecordService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
