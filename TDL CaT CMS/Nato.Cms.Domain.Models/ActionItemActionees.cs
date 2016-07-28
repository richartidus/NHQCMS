using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents an actionee (<see cref="DocumentOwner"/>) that is assigned to an <see cref="ActionItem"/>.
    /// </summary>
    public class ActionItemActionees : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemActionees"/> class.
        /// </summary>
        /// <param name="id">Database ID for the actionee / <see cref="ActionItem"/> link.</param>
        public ActionItemActionees(
            ActionItem actionItem,
            DocumentOwner actionee,
            ActioneeInclusionType inclusionType,
            int id = default(int))
            : base(id)
        {
            ActionItem = actionItem;
            Actionee = actionee;
            InclusionType = inclusionType;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemActionees"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected ActionItemActionees()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ActionItem"/> this actionee is assigned to.
        /// </summary>
        public virtual ActionItem ActionItem { get; protected set; }

        /// <summary>
        /// Gets or sets the actionee (<see cref="DocumentOwner"/>) that is assigned to an <see cref="ActionItem"/>.
        /// </summary>
        public virtual DocumentOwner Actionee { get; protected set; }

        /// <summary>
        /// Gets or sets whether the actionee is included or exempt for the <see cref="ActionItem"/>.
        /// </summary>
        public ActioneeInclusionType InclusionType { get; set; }
    }
}
