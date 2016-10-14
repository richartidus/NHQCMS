using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.GroupResolver
{
    /// <summary>
    /// Gets the <see cref="Group"/> from a <see cref="RecordReference"/>.
    /// </summary>
    internal class ReportReferenceResolver : BaseGroupResolver
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ReportReferenceResolver"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use when resolving <see cref="Group"/> from database.</param>
        public ReportReferenceResolver(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Resolves the <see cref="Group"/> from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the <see cref="Group"/> from.</param>
        /// <returns><see cref="Group"/> associated with the object.</returns>
        public override Group GetGroup(int sourceObjectId)
        {
            var reportReference = UnitOfWork.GetRepository<RecordReference>().Get(sourceObjectId);
            return reportReference.RecordAgendaItem.Report_Section_Header.Report.Meeting.Group;
        }
    }
}
