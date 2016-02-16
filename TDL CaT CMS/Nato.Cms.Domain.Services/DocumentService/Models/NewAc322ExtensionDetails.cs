namespace Nato.Cms.Domain.Services.DocumentService.Models
{
    /// <summary>
    /// Contains the details of a new AC322 that needs to be generated
    /// </summary>
    public class NewAc322ExtensionDetails : NewAc322Details
    {
        /// <summary>
        /// Id of the base AC322 Document
        /// </summary>
        public int BaseDocumentId { get; set; }
    }
}
