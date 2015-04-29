namespace Nato.Cms.App.Web.Filters.Authorization.GroupIdResolver
{
    public class IdResolver : IGroupIdResolver
    {
        public int GetGroupId(int originalObjectId)
        {
            return originalObjectId;
        }
    }
}