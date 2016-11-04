using System;

namespace Nato.Cms.Domain.Models.Exceptions
{
    /// <summary>
    /// Exception thrown when a <see cref="Group"/> is not a child of a parent <see cref="Group"/>.
    /// </summary>
    [Serializable]
    public class ParentGroupMismatchException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ParentGroupMismatchException"/> class.
        /// </summary>
        /// <param name="invalidChild">Group that was provided and caused the exception.</param>
        /// <param name="requiredParent">Group that <see cref="InvalidChild"/> must be a child of.</param>
        public ParentGroupMismatchException(Group invalidChild, Group requiredParent)
            : base($"Group {invalidChild.Name} is not a child of {requiredParent.Name}.")
        {
            InvalidChild = invalidChild;
            RequiredParent = requiredParent;
        }

        /// <summary>
        /// Gets the group that was provided and caused the exception.
        /// </summary>
        public Group InvalidChild { get; private set; }

        /// <summary>
        /// Gets the group that <see cref="InvalidChild"/> must be a child of.
        /// </summary>
        public Group RequiredParent { get; private set; }
    }
}
