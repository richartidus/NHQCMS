using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Resolves the Group ID from a value which is already a Group ID.
    /// </summary>
    class IdResolver : BaseGroupResolver
    {
        public IdResolver(UnitOfWork unitOfWork) : base(unitOfWork) { }

        public override Group GetGroup(int sourceObjectId)
        {
            return UnitOfWork.GetRepository<Group>().Get(sourceObjectId);
        }
    }
}