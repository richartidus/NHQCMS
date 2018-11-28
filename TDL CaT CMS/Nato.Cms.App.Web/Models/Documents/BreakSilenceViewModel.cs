using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model for the break silence modal.
    /// </summary>
    public class BreakSilenceViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BreakSilenceViewModel"/> class.
        /// </summary>
        /// <param name="id">The Id of the document.</param>
        public BreakSilenceViewModel(int id)
        {
            DocumentId = id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BreakSilenceViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding
        /// </remarks>
        public BreakSilenceViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Id of the Document to break the silence for.
        /// </summary>
        [Required]
        public int? DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the comment for the silence being broken.
        /// </summary>
        [Required]
        public string Comment { get; set; }
    }
}