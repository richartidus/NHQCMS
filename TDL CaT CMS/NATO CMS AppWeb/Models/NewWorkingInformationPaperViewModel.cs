using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used on the NewWorkingPaper view.
    /// </summary>
    public class NewWorkingInformationPaperViewModel
    {
        /// <summary>
        /// The document number but without the document title (title is added client-side).
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumberPrefix { get; set; }

        /// <summary>
        /// The display name of the group.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// The ID number of the group.
        /// </summary>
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

        private string m_title = string.Empty;

        /// <summary>
        /// The Title of the new working paper.
        /// </summary>
        [Required]
        public string Title {
            get
            {
                return m_title;
            }
            set
            {
                m_title = value.Trim();
            }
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
        /// Constructor
        /// </summary>
        public NewWorkingInformationPaperViewModel()
        {
            //Start create template as true.
            CreateTemplate = true;

            OriginatorsChoice = new ReleasabilityMembersViewModelModal();
        }
    }
}