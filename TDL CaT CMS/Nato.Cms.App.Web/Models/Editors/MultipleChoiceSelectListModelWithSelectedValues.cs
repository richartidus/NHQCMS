using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Editors
{
    /// <summary>
    /// Model for an editor which uses a <see cref="SelectList"/> to choose multiple options.
    /// </summary>
    public class MultipleChoiceSelectListModelWithSelectedValues
    {
        /// <summary>
        /// Gets the selected values.
        /// </summary>
        public IEnumerable<int> SelectedValues => SelectedValuesString.Split(';').Select(int.Parse);

        /// <summary>
        /// Gets or sets the selected users of the dropdown list./
        /// </summary>
        public List<User> SelectedUsers { get; set; }

        /// <summary>
        /// Gets or sets the stringified selected values.
        /// </summary>
        [Required(ErrorMessage = "At least one selection is required.")]
        public string SelectedValuesString { get; set; }

        /// <summary>
        /// Gets or sets a list of available choices.
        /// </summary>
        public SelectList AvailableChoices { get; set; }
    }
}