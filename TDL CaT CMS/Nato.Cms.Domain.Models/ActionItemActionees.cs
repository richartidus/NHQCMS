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
        public ActionItemActionees(int id = default(int))
            : base(id)
        {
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
        public virtual ActionItem ActionItem { get; set; }

        /// <summary>
        /// Gets or sets the actionee (<see cref="DocumentOwner"/>) that is assigned to an <see cref="ActionItem"/>.
        /// </summary>
        public virtual DocumentOwner DocumentOwner { get; set; }

        /// <summary>
        /// Gets or sets whether the actionee is included or exempt for the <see cref="ActionItem"/>.
        /// </summary>
        public ActioneeInclusionType InclusionType { get; set; }
    }
}
