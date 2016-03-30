using System;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.Authorization.GroupResolver
{
    /// <summary>
    /// Factory for getting a GroupResolver.
    /// </summary>
    internal class GroupResolverFactory
    {
        /// <summary>
        /// Unit of Work to use for resolving the group.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Creates a new instance of GroupResolverFactory.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for resolving the group.</param>
        public GroupResolverFactory(UnitOfWork unitOfWork)
        {
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets the correct group resolver for the passed group ID source.
        /// </summary>
        /// <param name="groupSource">The type of source to use to get the group.</param>
        /// <returns>Resolver for getting a group from a source object ID.</returns>
        public IGroupResolver GetGroupSource(GroupIdSource groupSource)
        {
            switch (groupSource)
            {
                case GroupIdSource.AccountId:
                    return new AccountResolver(m_unitOfWork);
                case GroupIdSource.ActionItemId:
                    return new ActionItemResolver(m_unitOfWork);
                case GroupIdSource.AgendaActionId:
                    return new AgendaActionResolver(m_unitOfWork);
                case GroupIdSource.AgendaItemId:
                    return new AgendaItemResolver(m_unitOfWork);
                case GroupIdSource.AgendaReferenceId:
                    return new AgendaReferenceResolver(m_unitOfWork);
                case GroupIdSource.ChangeProposalGroupId:
                    return new ChangeProposalGroupResolver(m_unitOfWork);
                case GroupIdSource.ChangeProposalId:
                    return new ChangeProposalResolver(m_unitOfWork);
                case GroupIdSource.ConfigurationItemId:
                    return new ConfigurationItemResolver(m_unitOfWork);
                case GroupIdSource.ConfigurationItemEditionId:
                    return new ConfigurationItemEditionResolver(m_unitOfWork);
                case GroupIdSource.DocumentId:
                    return new DocumentResolver(m_unitOfWork);
                case GroupIdSource.GroupId:
                    return new IdResolver(m_unitOfWork);
                case GroupIdSource.MeetingId:
                    return new MeetingResolver(m_unitOfWork);
                case GroupIdSource.MeetingActionItemId:
                    return new MeetingActionItemResolver(m_unitOfWork);
                case GroupIdSource.MovementId:
                    return new MovementResolver(m_unitOfWork);
                case GroupIdSource.ReportId:
                    return new ReportResolver(m_unitOfWork);
                case GroupIdSource.ReportActionId:
                    return new ReportActionResolver(m_unitOfWork);
                case GroupIdSource.ReportAgendaItemId:
                    return new ReportAgendaItemResolver(m_unitOfWork);
                case GroupIdSource.ReportReferenceId:
                    return new ReportReferenceResolver(m_unitOfWork);
                case GroupIdSource.ReportSectionHeaderId:
                    return new ReportSectionHeaderResolver(m_unitOfWork);
                case GroupIdSource.RevisionId:
                    return new RevisionResolver(m_unitOfWork);
                case GroupIdSource.SectionHeaderId:
                    return new SectionHeaderGroupResolver(m_unitOfWork);
                case GroupIdSource.VotingPeriodId:
                    return new VotingPeriodResolver(m_unitOfWork);

                default:
                    throw new NotImplementedException("Group ID source not implemented.");
            }
        }
    }
}
