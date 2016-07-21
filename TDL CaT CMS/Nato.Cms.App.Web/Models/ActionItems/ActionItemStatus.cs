using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.ActionItems
{
    /// <summary>
    /// Status for an <see cref="ActionItem"/>.
    /// </summary>
    public enum ActionItemStatus
    {
        /// <summary>
        /// Open <see cref="ActionItem"/>.
        /// </summary>
        Open,

        /// <summary>
        /// Closed <see cref="ActionItem"/>.
        /// </summary>
        Closed
    }
}