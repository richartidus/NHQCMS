namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Request model containing information sent with an AJAX request for a partial to generate a new document
    /// </summary>
    public class NewDocumentPartialViewRequest
    {
        /// <summary>
        /// Id of the group that the document originate from
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Type of document being created
        /// </summary>
        public int DocumentTypeId { get; set; }
    }
}
