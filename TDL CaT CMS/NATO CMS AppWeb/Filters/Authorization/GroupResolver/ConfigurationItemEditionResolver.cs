using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    class ConfigurationItemEditionResolver : BaseGroupResolver
    {
        public ConfigurationItemEditionResolver(UnitOfWork unitOfWork) : base(unitOfWork) { }

        public override Group GetGroup(int sourceObjectId)
        {
            var configurationItemEdition = UnitOfWork.GetRepository<ConfigurationItemEdition>().Get(sourceObjectId);
            return configurationItemEdition.ConfigurationItem.Group;
        }
    }
}