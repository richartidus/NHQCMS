using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    class ConfigurationItemResolver : BaseGroupResolver
    {
        public ConfigurationItemResolver(UnitOfWork unitOfWork) : base(unitOfWork) { }

        public override Group GetGroup(int sourceObjectId)
        {
            var configurationItem = UnitOfWork.GetRepository<ConfigurationItem>().Get(sourceObjectId);
            return configurationItem.Group;
        }
    }
}