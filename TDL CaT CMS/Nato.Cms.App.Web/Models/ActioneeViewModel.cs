using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model to represent an actionee assigned to a <see cref="RecordActionItem"/>.
    /// </summary>
    /// <remarks>
    /// An actionee is a type of <see cref="DocumentOwner"/>.
    /// </remarks>
    public class ActioneeViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActioneeViewModel"/> class.
        /// </summary>
        /// <param name="actionee">Domain object this view model represents.</param>
        public ActioneeViewModel(DocumentOwner actionee)
        {
            Id = actionee.Id;
            Abbreviation = actionee.Abbreviation;
        }

        /// <summary>
        /// Gets the <see cref="DataStoreEntityBase.Id"/> value.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the <see cref="DocumentOwner.Abbreviation"/> value.
        /// </summary>
        public string Abbreviation { get; private set; }
    }
}
