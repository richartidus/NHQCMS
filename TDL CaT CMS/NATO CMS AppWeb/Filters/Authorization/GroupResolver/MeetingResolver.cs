using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    class MeetingResolver : BaseGroupResolver
    {
        public MeetingResolver(UnitOfWork unitOfWork) : base(unitOfWork) { }

        public override Group GetGroup(int sourceObjectId)
        {
            var meeting = UnitOfWork.GetRepository<Meeting>().Get(sourceObjectId);
            return meeting.Group;
        }
    }
}