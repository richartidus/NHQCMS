using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Editors
{
    /// <summary>
    /// Model for an editor which uses a <see cref="SelectList"/> to choose multiple options.
    /// </summary>
    public class MultipleChoiceSelectListModel
    {
        /// <summary>
        /// Gets the selected values.
        /// </summary>
        public IEnumerable<int> SelectedValues => SelectedValuesString.Split(';').Select(int.Parse);

        /// <summary>
        /// Gets or sets the stringified selected values.
        /// </summary>
        [Required(ErrorMessage = "At least one selection is required.")]
        public string SelectedValuesString { get; set; }

        /// <summary>
        /// Gets or sets a list of available choices.
        /// </summary>
        public SelectList AvailableChoices { get; set; }

        /// <summary>
        /// Gets or sets the preselected items for the MultipleChoiceSelectList.
        /// </summary>
        public List<int> SelectedItems { get; set; }
    }
}