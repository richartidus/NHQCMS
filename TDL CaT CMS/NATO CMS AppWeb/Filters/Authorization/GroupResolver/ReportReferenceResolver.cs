using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from a report reference.
    /// </summary>
    internal class ReportReferenceResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from a report reference.
        /// </summary>
        public ReportReferenceResolver(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Resolves the group from the passed domain object ID.
        /// </summary>
        /// <param name="sourceObjectId">Database ID of the object to resolve the group from.</param>
        /// <returns>Group associated with the object.</returns>
        public override Group GetGroup(int sourceObjectId)
        {
            var reportReference = UnitOfWork.GetRepository<ReportReference>().Get(sourceObjectId);
            return reportReference.ReportAgendaItem.Report_Section_Header.Report.Meeting.Group;
        }
    }
}
