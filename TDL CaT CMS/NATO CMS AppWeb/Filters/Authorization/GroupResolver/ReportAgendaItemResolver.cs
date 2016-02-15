using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from a report agenda item.
    /// </summary>
    internal class ReportAgendaItemResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from a report agenda item.
        /// </summary>
        public ReportAgendaItemResolver(UnitOfWork unitOfWork)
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
            var reportAgendaItem = UnitOfWork.GetRepository<ReportAgendaItem>().Get(sourceObjectId);
            return reportAgendaItem.Report_Section_Header.Report.Meeting.Group;
        }
    }
}
