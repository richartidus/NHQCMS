using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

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

        /// <summary>
        /// Gets or sets the Title of the document
        /// </summary>
        [Required]
        [MaxLength(200, ErrorMessage = "The {0} field cannot exceed {1} characters.")]
        public override string Title
        {
            get => base.Title;
            set => base.Title = value;
        }
    }
}
