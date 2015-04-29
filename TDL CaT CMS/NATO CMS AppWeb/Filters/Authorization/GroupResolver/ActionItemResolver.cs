using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    class ActionItemResolver : BaseGroupResolver
    {
        public ActionItemResolver(UnitOfWork unitOfWork) : base(unitOfWork) { }

        public override Group GetGroup(int sourceObjectId)
        {
            var actionItem = UnitOfWork.GetRepository<ActionItem>().Get(sourceObjectId);
            return actionItem.Meeting.Group;
        }
    }
}