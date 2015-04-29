namespace Nato.Cms.App.Web.Filters.Authorization.GroupIdResolver
{
    public interface IGroupIdResolver
    {
        int GetGroupId(int originalObjectId);
    }
}
