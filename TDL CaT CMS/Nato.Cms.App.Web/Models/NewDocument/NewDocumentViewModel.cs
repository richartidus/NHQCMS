using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Validation;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// Base view model containing logic common to all view models used in the generation of new documents
    /// </summary>
    public class NewDocumentViewModel
    {
        /// <summary>
        /// Variable behind property <see cref="Title"/>
        /// </summary>
        private string m_title = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewDocumentViewModel"/> class.
        /// </summary>
        protected NewDocumentViewModel()
        {
            // Start create template as true.
            CreateTemplate = true;
        }

        /// <summary>
        /// Gets or sets the database ID of the group the document is being generated under.
        /// </summary>
        /// <remarks>
        /// This ID is used in the view only.
        /// </remarks>
        [Required]
        public int GroupId { get; set; }

        /// <summary>
        /// The classification of the new working paper.
        /// </summary>
        [Required]
        public ClassificationEditorModel Classification { get; set; }

        /// <summary>
        /// The releasability of the new working paper.
        /// </summary>
        public ReleasabilityEditorModel Releasability { get; set; }

        /// <summary>
        /// The Title of the new working paper.
        /// </summary>
        [Required]
        [MaxLengthNoInherit(100, ErrorMessage = "The {0} field cannot exceed {1} characters.")]
        public virtual string Title
        {
            get { return m_title; }
            set { m_title = value.Trim(); }
        }

        /// <summary>
        /// Whether a template should be created for the new document.
        /// </summary>
        [Required]
        [DisplayName("Template")]
        public bool CreateTemplate { get; set; }

        /// <summary>
        /// The type of template to use.
        /// </summary>
        [DisplayName("Template Type")]
        public TemplateType? TemplateType { get; set; }

        /// <summary>
        /// List of template types to show in the view.
        /// </summary>
        public SelectList TemplateTypes { get; set; }
    }
}
