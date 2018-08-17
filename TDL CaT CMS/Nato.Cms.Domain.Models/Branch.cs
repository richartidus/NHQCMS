namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// A branch
    /// </summary>
    public class Branch : DataStoreEntityBase
    {
        /// <summary>
        /// Gets or sets the Name of the <see cref="Branch"/>.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets the display name of the <see cref="Branch"/> head.
        /// </summary>
        public string HeadOfBranchDisplayName
        {
            get
            {
                var returnString = string.Empty;
                if (BranchHead == null)
                {
                    returnString = "To be determined";
                }
                else
                {
                    returnString = BranchHead.DisplayName;
                }

                return returnString;
            }
        }

        /// <summary>
        /// Gets or sets the Head of the <see cref="Branch"/>.
        /// </summary>
        public virtual User BranchHead { get; set; }
    }
}
