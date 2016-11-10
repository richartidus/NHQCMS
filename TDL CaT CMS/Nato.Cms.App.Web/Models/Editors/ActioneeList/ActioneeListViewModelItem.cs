using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Editors.ActioneeList
{
    /// <summary>
    /// View model for each list item in an <see cref="ActioneeListViewModel"/>.
    /// </summary>
    public class ActioneeListViewModelItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActioneeListViewModelItem"/> class.
        /// </summary>
        /// <param name="actionee">Actionee the list item is to represent.</param>
        public ActioneeListViewModelItem(DocumentOwner actionee)
        {
            Value = actionee.Id;
            Label = actionee.Abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ActioneeListViewModelItem"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC binding.</remarks>
        public ActioneeListViewModelItem()
        {
        }

        /// <summary>
        /// Gets or sets the actual value for the list item.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the label to display in the list item.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether state of the checkbox for the list item.
        /// </summary>
        public bool Checked { get; set; }
    }
}
