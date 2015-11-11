namespace Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes
{
    /// <summary>
    /// Represents a file that is a revision of a Working Paper within SharePoint.
    /// </summary>
    public class WorkingPaper : DocumentRevision
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string CONTENT_TYPE_ID =
            "0x010100A4227B11226946D3AE103A1282F39DF3006349C0E906D44376B9A4BF54E2DAEB4E";

        /// <summary>
        /// Content type for a file that is a revision of a Working Paper within SharePoint.
        /// </summary>
        public WorkingPaper() : base(CONTENT_TYPE_ID) { }
    }
}
