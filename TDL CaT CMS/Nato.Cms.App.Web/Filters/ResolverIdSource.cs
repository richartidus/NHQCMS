using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Sources a domain object can be resolved from.
    /// </summary>
    public enum ResolverIdSource
    {
        AccountId,

        AgendaItemId,

        AgendaReferenceId,

        /// <summary>
        /// Resolves from a <see cref="BaseAction"/> ID.
        /// </summary>
        BaseActionId,

        BaseActionItemId,

        ChangeProposalGroupId,

        ChangeProposalId,

        ConfigurationItemId,

        ConfigurationItemEditionId,

        DocumentId,

        GroupId,

        MeetingId,

        MovementId,

        ReportId,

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
