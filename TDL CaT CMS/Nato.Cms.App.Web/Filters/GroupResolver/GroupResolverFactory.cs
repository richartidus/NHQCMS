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
        public IGroupResolver GetResolver(ResolverIdSource resolverSource)
        {
            switch (resolverSource)
            {
                case ResolverIdSource.AccountId:
                    return new AccountResolver(_unitOfWork);
                case ResolverIdSource.ActionItemResponseId:
                    return new ActionItemResponseResolver(_unitOfWork);
                case ResolverIdSource.AgendaId:
                    return new AgendaResolver(_unitOfWork);
                case ResolverIdSource.AgendaAgendaItemId:
                    return new AgendaAgendaItemResolver(_unitOfWork);
                case ResolverIdSource.AgendaReferenceId:
                    return new AgendaReferenceResolver(_unitOfWork);
                case ResolverIdSource.AgendaSectionHeaderId:
                    return new AgendaSectionHeaderResolver(_unitOfWork);
                case ResolverIdSource.BaseActionId:
                    return new BaseActionResolver(_unitOfWork);
                case ResolverIdSource.BaseActionItemId:
                    return new BaseActionItemResolver(_unitOfWork);
                case ResolverIdSource.BaseReferenceId:
                    return new BaseReferenceResolver(_unitOfWork);
                case ResolverIdSource.RecordActionCommentId:
                    return new RecordActionCommentResolver(_unitOfWork);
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
                case ResolverIdSource.MovementId:
                    return new MovementResolver(_unitOfWork);
                case ResolverIdSource.RecordId:
                    return new RecordResolver(_unitOfWork);
                case ResolverIdSource.RecordAgendaItemId:
                    return new RecordAgendaItemResolver(_unitOfWork);
                case ResolverIdSource.RecordReferenceId:
                    return new RecordReferenceResolver(_unitOfWork);
                case ResolverIdSource.RecordSectionHeaderId:
                    return new RecordSectionHeaderResolver(_unitOfWork);
                case ResolverIdSource.RevisionId:
                    return new RevisionResolver(_unitOfWork);
                case ResolverIdSource.RevisionVotingPeriodLinkId:
                    return new RevisionVotingPeriodLinkResolver(_unitOfWork);
                case ResolverIdSource.VotingPeriodId:
                    return new VotingPeriodResolver(_unitOfWork);

                default:
                    throw new NotImplementedException("Group ID source not implemented.");
            }
        }
    }
}
