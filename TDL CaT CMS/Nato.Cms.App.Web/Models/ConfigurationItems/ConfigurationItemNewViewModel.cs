using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.ConfigurationItems
{
    /// <summary>
    /// View model for creating a new <see cref="ConfigurationItem"/>.
    /// </summary>
    public class ConfigurationItemNewViewModel : ConfigurationItemViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the <see cref="Group"/> to associate the new item with.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="DocumentOwner"/> responsible for the new item.
        /// </summary>
        public int CustodianId { get; set; }

        /// <summary>
        /// Gets or sets the list of available custodians to select from.
        /// </summary>
        public SelectList Custodians { get; set; }
    }
}