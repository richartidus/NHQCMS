using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Sources a domain object can be resolved from.
    /// </summary>
    public enum ResolverIdSource
    {
        AccountId,

        ActionItemId,

        AgendaItemId,

        AgendaActionId,

        AgendaReferenceId,

        ChangeProposalGroupId,

        ChangeProposalId,

        ConfigurationItemId,

        ConfigurationItemEditionId,

        DocumentId,

        GroupId,

        MeetingId,

        MeetingActionItemId,

        MovementId,

        ReportId,

        ReportActionId,

        ReportAgendaItemId,

        ReportReferenceId,

        ReportSectionHeaderId,

        RevisionId,

        SectionHeaderId,

        /// <summary>
        /// Resolves from a <see cref="User"/> ID.
        /// </summary>
        UserId,

        VotingPeriodId
    }
}
