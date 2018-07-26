using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Editors.ClassificationEditor
{
    /// <summary>
    /// Model for the <see cref="Classification"/> editor template.
    /// </summary>
    public class ClassificationEditorModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ClassificationEditorModel"/> class.
        /// </summary>
        public ClassificationEditorModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassificationEditorModel"/> class.
        /// </summary>
        /// <param name="id">The Id to set.</param>
        public ClassificationEditorModel(int id)
        {
            ClassificationId = id;
        }

        /// <summary>
        /// Gets or sets the Id for the <see cref="Classification"/>.
        /// </summary>
        [Required]
        [DisplayName("Classification")]
        public int? ClassificationId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Classification"/>s to populate the <see cref="SelectList"/>.
        /// </summary>
        public SelectList Classifications { get; set; }
    }
}