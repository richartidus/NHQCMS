using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    interface IGroupResolver
    {
        Group GetGroup(int sourceObjectId);
    }
}
