using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Editors.SearchTypeAheadEditor
{
    /// <summary>
    /// Model for the SearchTypeAheadEditor.
    /// </summary>
    [Bind(Include = "Id")]
    public class SearchTypeAheadEditorModel
    {
        /// <summary>
        /// Gets or sets the Id of the type ahead data result.
        /// </summary>
        [Required]
        public int Id { get; set; }
    }
}