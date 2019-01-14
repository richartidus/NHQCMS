namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// A branch
    /// </summary>
    public class Branch : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Branch"/> class.
        /// </summary>
        /// <param name="id">The Id to set.</param>
        public Branch(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Branch"/> class.
        /// </summary>
        public Branch()
        {
        }

        /// <summary>
        /// Gets or sets the Name of the <see cref="Branch"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the Head of the <see cref="Branch"/>.
        /// </summary>
        public virtual User BranchHead { get; set; }
    }
}
