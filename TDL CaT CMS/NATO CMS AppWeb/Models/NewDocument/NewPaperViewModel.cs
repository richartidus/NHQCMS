using System.ComponentModel;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model used by views for generating new capability team paper documents
    /// </summary>
    public class NewPaperViewModel:NewCapabilityTeamDocumentViewModel
    {
        /// <summary>
        /// The document number but without the document title (title is added client-side).
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumberPrefix { get; set; }

        /// <summary>
        /// The type of template to generate.
        /// </summary>
        [DisplayName("Template Type")]
        public TemplateType? TemplateType { get; set; }
    }
}
