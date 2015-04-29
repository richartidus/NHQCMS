using System;
using Nato.Cms.App.Web.Filters.Authorization.GroupIdResolver;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    public static class GroupIdResolverFactory
    {
        public static IGroupIdResolver GetGroupSource(GroupSource groupSource)
        {
            switch (groupSource)
            {
                case GroupSource.Id:
                    return new IdResolver();
                default:
                    throw new NotImplementedException("Group source not implemented.");
            }
        }
    }
}