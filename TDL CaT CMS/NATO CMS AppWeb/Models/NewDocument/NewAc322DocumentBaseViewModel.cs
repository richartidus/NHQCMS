using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// The base class for an Ac322 Document
    /// </summary>
    public abstract class NewAc322DocumentBaseViewModel : NewImsDocumentViewModel
    {
        /// <summary>
        /// Subtype of the document
        /// </summary>
        [Required]
        [DisplayName("Document Type")]
        public Ac322DocumentSubType? SubType { get; set; }

        /// <summary>
        /// List of SubTypes
        /// </summary>
        public SelectList SubTypes { get; set; }

    }
}