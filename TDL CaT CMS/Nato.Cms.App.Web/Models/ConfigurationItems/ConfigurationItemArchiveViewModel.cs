using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.ConfigurationItems
{
    /// <summary>
    /// View model for archiving a <see cref="ConfigurationItem"/>.
    /// </summary>
    public class ConfigurationItemArchiveViewModel : ConfigurationItemViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Group"/> the item is associated with.
        /// </summary>
        public int GroupId { get; set; }
    }
}