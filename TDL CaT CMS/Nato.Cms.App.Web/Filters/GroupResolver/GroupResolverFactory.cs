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
        /// <param name="resolverSource">The type of source to use to get the group.</param>
        /// <returns>Resolver for getting a group from a source object ID.</returns>
        public IGroupResolver GetGroupSource(ResolverIdSource resolverSource)
        {
            switch (resolverSource)
            {
                case ResolverIdSource.AccountId:
                    return new AccountResolver(_unitOfWork);
                case ResolverIdSource.ActionItemId:
                    return new ActionItemResolver(_unitOfWork);
                case ResolverIdSource.AgendaActionId:
                    return new AgendaActionResolver(_unitOfWork);
                case ResolverIdSource.AgendaItemId:
                    return new AgendaItemResolver(_unitOfWork);
                case ResolverIdSource.AgendaReferenceId:
                    return new AgendaReferenceResolver(_unitOfWork);
                case ResolverIdSource.ChangeProposalGroupId:
                    return new ChangeProposalGroupResolver(_unitOfWork);
                case ResolverIdSource.ChangeProposalId:
                    return new ChangeProposalResolver(_unitOfWork);
                case ResolverIdSource.ConfigurationItemId:
                    return new ConfigurationItemResolver(_unitOfWork);
                case ResolverIdSource.ConfigurationItemEditionId:
                    return new ConfigurationItemEditionResolver(_unitOfWork);
                case ResolverIdSource.DocumentId:
                    return new DocumentResolver(_unitOfWork);
                case ResolverIdSource.GroupId:
                    return new IdResolver(_unitOfWork);
                case ResolverIdSource.MeetingId:
                    return new MeetingResolver(_unitOfWork);
                case ResolverIdSource.MeetingActionItemId:
                    return new MeetingActionItemResolver(_unitOfWork);
                case ResolverIdSource.MovementId:
                    return new MovementResolver(_unitOfWork);
                case ResolverIdSource.ReportId:
                    return new ReportResolver(_unitOfWork);
                case ResolverIdSource.ReportActionId:
                    return new ReportActionResolver(_unitOfWork);
                case ResolverIdSource.ReportAgendaItemId:
                    return new ReportAgendaItemResolver(_unitOfWork);
                case ResolverIdSource.ReportReferenceId:
                    return new ReportReferenceResolver(_unitOfWork);
                case ResolverIdSource.ReportSectionHeaderId:
                    return new ReportSectionHeaderResolver(_unitOfWork);
                case ResolverIdSource.RevisionId:
                    return new RevisionResolver(_unitOfWork);
                case ResolverIdSource.SectionHeaderId:
                    return new SectionHeaderResolver(_unitOfWork);
                case ResolverIdSource.VotingPeriodId:
                    return new VotingPeriodResolver(_unitOfWork);

                default:
                    throw new NotImplementedException("Group ID source not implemented.");
            }
        }
    }
}
