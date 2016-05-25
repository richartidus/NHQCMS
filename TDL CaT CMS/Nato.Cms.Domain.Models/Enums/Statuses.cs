namespace Nato.Cms.Models.Domain.Enums
{
    /// <summary>
    /// The sector a person can belong to.
    /// </summary>
    public enum Statuses
    {
        /// <summary>
        /// Sector for people who work for a nation (e.g. government / military).
        /// </summary>
        National = 1,

        /// <summary>
        /// Sector for people who work for NATO.
        /// </summary>
        NATO = 2,

        /// <summary>
        /// Sector for people who work for a company.
        /// </summary>
        Industry = 3
    }
}
