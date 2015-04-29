using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    abstract class BaseGroupResolver : IGroupResolver
    {
        protected readonly UnitOfWork UnitOfWork;

        protected BaseGroupResolver(UnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }

        public abstract Group GetGroup(int sourceObjectId);
    }
}