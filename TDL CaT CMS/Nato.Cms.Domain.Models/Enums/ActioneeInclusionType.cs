namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// The types of actionee (<see cref="DocumentOwner"/>) inclusion.
    /// </summary>
    public enum ActioneeInclusionType
    {
        /// <summary>
        /// The actionee is explicitly included.
        /// </summary>
        ExplictlyIncluded = 1,

        /// <summary>
        /// The actionee has exempt themselves.
        /// </summary>
        SelfExempt = 2
    }
}
