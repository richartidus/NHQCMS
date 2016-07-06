using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.GroupResolver
{
    /// <summary>
    /// Factory for getting a GroupResolver.
    /// </summary>
    internal class GroupResolverFactory
    {
        /// <summary>
        /// Unit of Work to use for resolving the <see cref="Group"/>.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="GroupResolverFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use when resolving <see cref="Group"/> from database.</param>
        public GroupResolverFactory(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
                    return new AccountResolver(_unitOfWork);
                case GroupIdSource.ActionItemId:
                    return new ActionItemResolver(_unitOfWork);
                case GroupIdSource.AgendaActionId:
                    return new AgendaActionResolver(_unitOfWork);
                case GroupIdSource.AgendaItemId:
                    return new AgendaItemResolver(_unitOfWork);
                case GroupIdSource.AgendaReferenceId:
                    return new AgendaReferenceResolver(_unitOfWork);
                case GroupIdSource.ChangeProposalGroupId:
                    return new ChangeProposalGroupResolver(_unitOfWork);
                case GroupIdSource.ChangeProposalId:
                    return new ChangeProposalResolver(_unitOfWork);
                case GroupIdSource.ConfigurationItemId:
                    return new ConfigurationItemResolver(_unitOfWork);
                case GroupIdSource.ConfigurationItemEditionId:
                    return new ConfigurationItemEditionResolver(_unitOfWork);
                case GroupIdSource.DocumentId:
                    return new DocumentResolver(_unitOfWork);
                case GroupIdSource.GroupId:
                    return new IdResolver(_unitOfWork);
                case GroupIdSource.MeetingId:
                    return new MeetingResolver(_unitOfWork);
                case GroupIdSource.MeetingActionItemId:
                    return new MeetingActionItemResolver(_unitOfWork);
                case GroupIdSource.MovementId:
                    return new MovementResolver(_unitOfWork);
                case GroupIdSource.ReportId:
                    return new ReportResolver(_unitOfWork);
                case GroupIdSource.ReportActionId:
                    return new ReportActionResolver(_unitOfWork);
                case GroupIdSource.ReportAgendaItemId:
                    return new ReportAgendaItemResolver(_unitOfWork);
                case GroupIdSource.ReportReferenceId:
                    return new ReportReferenceResolver(_unitOfWork);
                case GroupIdSource.ReportSectionHeaderId:
                    return new ReportSectionHeaderResolver(_unitOfWork);
                case GroupIdSource.RevisionId:
                    return new RevisionResolver(_unitOfWork);
                case GroupIdSource.SectionHeaderId:
                    return new SectionHeaderResolver(_unitOfWork);
                case GroupIdSource.VotingPeriodId:
                    return new VotingPeriodResolver(_unitOfWork);

                default:
                    throw new NotImplementedException("Group ID source not implemented.");
            }
        }
    }
}
