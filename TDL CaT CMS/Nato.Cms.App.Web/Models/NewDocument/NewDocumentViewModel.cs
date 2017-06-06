using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Models;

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
            OriginatorsChoice = new ReleasabilityMembersViewModelModal();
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
        [DisplayName("Classification")]
        public int ClassificationId { get; set; }

        /// <summary>
        /// The releasability of the new working paper.
        /// </summary>
        [Required]
        [DisplayName("Releasability")]
        public int? ReleasabilityId { get; set; }

        /// <summary>
        /// The Title of the new working paper.
        /// </summary>
        [Required]
        [MaxLength(100, ErrorMessage = "The {0} field cannot exceed {1} characters.")]
        public string Title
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
        /// Drop down list of Classifications.
        /// </summary>
        public SelectList Classifications { get; set; }

        /// <summary>
        /// Drop down list of Releasabilities.
        /// </summary>
        public SelectList Releasabilities { get; set; }

        /// <summary>
        /// Originators Choice releasability, used in JS to work out when Originators Choice has been selected.
        /// </summary>
        public Releasability OriginatorsChoiceReleasability { get; set; }

        /// <summary>
        /// Selected communities/nations for Originators Choice (if selected as a releasability).
        /// </summary>
        [DisplayName("Originators Choice")]
        public ReleasabilityMembersViewModelModal OriginatorsChoice { get; set; }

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
