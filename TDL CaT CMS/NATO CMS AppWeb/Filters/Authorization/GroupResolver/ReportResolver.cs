using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    class ReportResolver : BaseGroupResolver
    {
        public ReportResolver(UnitOfWork unitOfWork) : base(unitOfWork) { }

        public override Group GetGroup(int sourceObjectId)
        {
            var report = UnitOfWork.GetRepository<Report>().Get(sourceObjectId);
            return report.Meeting.Group;
        }
    }
}