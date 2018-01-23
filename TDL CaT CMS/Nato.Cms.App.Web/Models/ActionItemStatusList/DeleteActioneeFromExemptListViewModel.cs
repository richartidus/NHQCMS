using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.ActionItemStatusList
{
    /// <summary>
    /// View model to represent an actionee assigned to the exempt list in the <see cref="BaseActionItem"/>.
    /// </summary>
    /// <remarks>
    /// An actionee is a type of <see cref="DocumentOwner"/>.
    /// </remarks>
    public class DeleteActioneeFromExemptListViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteActioneeFromExemptListViewModel"/> class.
        /// </summary>
        /// <param name="exemptActionee">The Actionee this view-model represents.</param>
        /// <param name="actionItem">The <see cref="BaseActionItem"/> being modified.</param>
        public DeleteActioneeFromExemptListViewModel(DocumentOwner exemptActionee, BaseActionItem actionItem)
        {
            if (exemptActionee == null)
            {
                throw new ArgumentNullException(nameof(exemptActionee));
            }

            if (actionItem == null)
            {
                throw new ArgumentNullException(nameof(actionItem));
            }

            ActionItemId = actionItem.Id;
            ActioneeId = exemptActionee.Id;
            ActioneeName = exemptActionee.Name;
            ActioneeAbbreviation = exemptActionee.Abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteActioneeFromExemptListViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor used for MVC model binding.</remarks>
        public DeleteActioneeFromExemptListViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the Actionee <see cref="DataStoreEntityBase.Id"/> value.
        /// </summary>
        [Required]
        public int ActioneeId { get; set; }

        /// <summary>
        /// Gets or sets the ActionItem <see cref="DataStoreEntityBase.Id"/> value.
        /// </summary>
        [Required]
        public int ActionItemId { get; set; }

        /// <summary>
        /// Gets the Actionee's name.
        /// </summary>
        [DisplayName("Actionee Name")]
        public string ActioneeName { get; private set; }

        /// <summary>
        /// Gets the Actionee's abbreviation.
        /// </summary>
        [DisplayName("Actionee Abbreviation")]
        public string ActioneeAbbreviation { get; private set; }
    }
}
