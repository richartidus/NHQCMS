using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.Meetings.Reports.SectionHeaders.AgendaItems.References
{
    /// <summary>
    /// Service for working with <see cref="RecordReference"/>.
    /// </summary>
    public class RecordReferenceService : BaseReferenceService<RecordReference>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RecordReferenceService"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for data access.</param>
        public RecordReferenceService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }
    }
}
