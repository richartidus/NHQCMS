using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.NewDocument.NewNumberJsonRequests
{
    /// <summary>
    /// Json request information to generate an AC/322 Extension number
    /// </summary>
    public class NewAc322ExtensionNumberJsonRequest
    {
        /// <summary>
        /// Gets or sets the id of the document that the new ac322 document will extend
        /// </summary>
        public int RelatedDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the type of AC322 document being generated
        /// </summary>
        public Ac322DocumentSubType Type { get; set; }
    }
}
