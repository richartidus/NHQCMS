using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Models.Voting;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Sources a domain object can be resolved from.
    /// </summary>
    public enum ResolverIdSource
    {
        /// <summary>
        /// Resolves from a <see cref="Account"/> ID.
        /// </summary>
        AccountId,

        /// <summary>
        /// Resolve from a <see cref="ActionItemResponse"/> ID.
        /// </summary>
        ActionItemResponseId,

        /// <summary>
        /// Resolves from a <see cref="Agenda"/> ID.
        /// </summary>
        AgendaId,

        /// <summary>
        /// Resolves from a <see cref="AgendaAgendaItem"/> ID.
        /// </summary>
        AgendaAgendaItemId,

        /// <summary>
        /// Resolves from a <see cref="AgendaReference"/> ID.
        /// </summary>
        AgendaReferenceId,

        /// <summary>
        /// Resolves from a <see cref="AgendaSectionHeader"/> ID.
        /// </summary>
        AgendaSectionHeaderId,

        /// <summary>
        /// Resolves from a <see cref="BaseAction"/> ID.
        /// </summary>
        BaseActionId,

        /// <summary>
        /// Resolves from a <see cref="BaseActionItem"/> ID.
        /// </summary>
        BaseActionItemId,

        /// <summary>
        /// Resolves from a <see cref="BaseReference"/> ID.
        /// </summary>
        BaseReferenceId,

        /// <summary>
        /// Resolves from a <see cref="RecordActionComment"/> ID.
        /// </summary>
        RecordActionCommentId,

        /// <summary>
        /// Resolves from a <see cref="ChangeProposalGroupBase"/> ID.
        /// </summary>
        ChangeProposalGroupId,

        /// <summary>
        /// Resolves from a <see cref="ChangeProposal"/> ID.
        /// </summary>
        ChangeProposalId,

        /// <summary>
        /// Resolves from a <see cref="ConfigurationItem"/> ID.
        /// </summary>
        ConfigurationItemId,

        /// <summary>
        /// Resolves from a <see cref="ConfigurationItemEdition"/> ID.
        /// </summary>
        ConfigurationItemEditionId,

        /// <summary>
        /// Resolves from a <see cref="Document"/> ID.
        /// </summary>
        DocumentId,

        /// <summary>
        /// Resolves from a <see cref="Group"/> ID.
        /// </summary>
        GroupId,

        /// <summary>
        /// Resolves from a <see cref="Meeting"/> ID.
        /// </summary>
        MeetingId,

        /// <summary>
        /// Resolves from a <see cref="Movement"/> ID.
        /// </summary>
        MovementId,

        /// <summary>
        /// Resolves from a <see cref="Record"/> ID.
        /// </summary>
        RecordId,

        /// <summary>
        /// Resolves from a <see cref="RecordAgendaItem"/> ID.
        /// </summary>
        RecordAgendaItemId,

        /// <summary>
        /// Resolves from a <see cref="RecordReference"/> ID.
        /// </summary>
        RecordReferenceId,

        /// <summary>
        /// Resolves from a <see cref="RecordSectionHeader"/> ID.
        /// </summary>
        RecordSectionHeaderId,

        /// <summary>
        /// Resolves from a <see cref="Revision"/> ID.
        /// </summary>
        RevisionId,

        /// <summary>
        /// Resolves from a <see cref="RevisionVotingPeriodLink"/> ID.
        /// </summary>
        RevisionVotingPeriodLinkId,

        /// <summary>
        /// Resolves from a <see cref="User"/> ID.
        /// </summary>
        UserId,

        /// <summary>
        /// Resolves from a <see cref="VotingPeriod"/> ID.
        /// </summary>
        VotingPeriodId
    }
}
