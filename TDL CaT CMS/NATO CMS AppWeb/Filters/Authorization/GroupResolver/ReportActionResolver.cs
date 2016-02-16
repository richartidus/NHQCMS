using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from a Report Action.
    /// </summary>
    internal class ReportActionResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from a Report Action.
        /// </summary>
        public ReportActionResolver(UnitOfWork unitOfWork)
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
            var reportAction = UnitOfWork.GetRepository<ReportAction>().Get(sourceObjectId);
            return reportAction.ReportAgendaItem.Report_Section_Header.Report.Meeting.Group;
        }
    }
}
