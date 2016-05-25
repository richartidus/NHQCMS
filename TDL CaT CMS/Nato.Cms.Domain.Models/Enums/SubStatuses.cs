namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// The sub sector the person belongs to. Used when <see cref="Statuses"/> is National or NATO.
    /// </summary>
    public enum SubStatuses
    {
        /// <summary>
        /// Sub sector for people who are in the military.
        /// </summary>
        Military = 0,

        /// <summary>
        /// Sub sector for people who are civilians (non-military).
        /// </summary>
        Civilian = 1
    }
}
