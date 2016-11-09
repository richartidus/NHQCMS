using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model to represent an actionee assigned to a <see cref="RecordActionItem"/> with a property on whether
    /// they are included or not.
    /// </summary>
    /// <remarks>
    /// An actionee is a type of <see cref="DocumentOwner"/>.
    /// </remarks>
    public class ActioneeInclusionViewModel : ActioneeViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActioneeInclusionViewModel"/> class.
        /// </summary>
        /// <param name="actionee">Domain object this view model represents.</param>
        /// <param name="isIncluded">Whether the actionee is included or not.</param>
        public ActioneeInclusionViewModel(DocumentOwner actionee, bool isIncluded)
            : base(actionee)
        {
            IsIncluded = isIncluded;
        }

        /// <summary>
        /// Gets a value indicating whether the actionee is included or not.
        /// </summary>
        public bool IsIncluded { get; private set; }
    }
}
