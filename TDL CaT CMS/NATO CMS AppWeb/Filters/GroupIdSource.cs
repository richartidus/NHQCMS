namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Sources a group ID can be resolved from.
    /// </summary>
    public enum GroupIdSource
    {
        Id,
        MeetingId,
        ConfigurationItemId,
        ConfigurationItemEditionId,
        DocumentFileId,
        ReportId,
        MovementId,
        ActionItemId,
        DocumentId
    }
}