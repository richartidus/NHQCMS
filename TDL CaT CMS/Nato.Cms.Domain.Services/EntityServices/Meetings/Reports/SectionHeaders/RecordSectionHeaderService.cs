using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders
{
    /// <summary>
    /// Service for working with <see cref="RecordSectionHeader"/> entities.
    /// </summary>
    public class RecordSectionHeaderService : PositionalEntityService<RecordSectionHeader>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordSectionHeaderService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public RecordSectionHeaderService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
