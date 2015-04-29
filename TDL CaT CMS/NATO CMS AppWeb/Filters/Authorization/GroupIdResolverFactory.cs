using System;
using Nato.Cms.App.Web.Filters.Authorization.GroupIdResolver;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Factory for getting a GroupIdResolver.
    /// </summary>
    public static class GroupIdResolverFactory
    {
        /// <summary>
        /// Gets the correct group ID resolver for the passed group ID source.
        /// </summary>
        /// <param name="groupSource">The source to use to get the group ID.</param>
        /// <returns>Resolver for getting group IDs from a group source.</returns>
        public static IGroupIdResolver GetGroupSource(GroupIdSource groupSource)
        {
            switch (groupSource)
            {
                case GroupIdSource.Id:
                    return new IdResolver();
                default:
                    throw new NotImplementedException("Group ID source not implemented.");
            }
        }
    }
}