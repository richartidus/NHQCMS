using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Gets the group from a report section header.
    /// </summary>
    internal class ReportSectionHeaderResolver : BaseGroupResolver
    {
        /// <summary>
        /// Creates a resolver that gets a group from a report section header.
        /// </summary>
        public ReportSectionHeaderResolver(UnitOfWork unitOfWork)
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
            var reportSectionHeader = UnitOfWork.GetRepository<ReportSectionHeader>().Get(sourceObjectId);
            return reportSectionHeader.Report.Meeting.Group;
        }
    }
}
