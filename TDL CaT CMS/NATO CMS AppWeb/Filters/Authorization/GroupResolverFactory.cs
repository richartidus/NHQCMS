using System;
using Nato.Cms.App.Web.Filters.Authorization.GroupResolver;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Factory for getting a GroupIdResolver.
    /// </summary>
    class GroupResolverFactory
    {
        private readonly UnitOfWork m_unitOfWork;

        public GroupResolverFactory(UnitOfWork unitOfWork)
        {
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets the correct group resolver for the passed group ID source.
        /// </summary>
        /// <param name="groupSource">The source to use to get the group ID.</param>
        /// <returns>Resolver for getting a group from a group source.</returns>
        public IGroupResolver GetGroupSource(GroupIdSource groupSource)
        {
            switch (groupSource)
            {
                case GroupIdSource.Id:
                    return new IdResolver(m_unitOfWork);
                case GroupIdSource.ActionItemId:
                    return new ActionItemResolver(m_unitOfWork);
                case GroupIdSource.ConfigurationItemId:
                    return new ConfigurationItemResolver(m_unitOfWork);
                case GroupIdSource.ConfigurationItemEditionId:
                    return new ConfigurationItemEditionResolver(m_unitOfWork);
                case GroupIdSource.DocumentId:
                    return new DocumentResolver(m_unitOfWork);
                case GroupIdSource.MeetingId:
                    return new MeetingResolver(m_unitOfWork);
                case GroupIdSource.ReportId:
                    return new ReportResolver(m_unitOfWork);
                default:
                    throw new NotImplementedException("Group ID source not implemented.");
            }
        }
    }
}