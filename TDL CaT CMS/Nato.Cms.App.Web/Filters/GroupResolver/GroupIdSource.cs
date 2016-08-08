namespace Nato.Cms.App.Web.Filters.GroupResolver
{
    /// <summary>
    /// Sources a group can be resolved from.
    /// </summary>
    public enum GroupIdSource
    {
        AccountId,

        AgendaItemId,

        AgendaActionId,

        AgendaReferenceId,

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

        ReportActionId,

        ReportAgendaItemId,

        ReportReferenceId,

        ReportSectionHeaderId,

        RevisionId,

        SectionHeaderId,

        VotingPeriodId
    }
}
