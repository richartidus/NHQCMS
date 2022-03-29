using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.ConfigurationItems
{
    /// <summary>
    /// View model for list views of <see cref="ConfigurationItem"/>s.
    /// </summary>
    public class ConfigurationItemListViewModel
    {
        public ConfigurationItemListViewModel(User currentUser, Group group, IEnumerable<ConfigurationItemViewModel> configurationItems)
        {
            GroupId = group.Id;
            GroupName = group.Name;
            CanCreateNew = currentUser.SuperUser || currentUser.IsDLSS();
            ConfigurationItems = configurationItems;
        }

		/// <summary>
		/// Gets the <see cref="DataStoreEntityBase.Id"/> of the <see cref="Group"/> the <see cref="ConfigurationItems"/> are for.
		/// </summary>
		public int GroupId { get; }

        /// <summary>
        /// Gets the <see cref="Group.Name"/> of the <see cref="Group"/> the <see cref="ConfigurationItems"/> are for.
        /// </summary>
        public string GroupName { get; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can create new
        /// </summary>
        public bool CanCreateNew { get; set; }


        /// <summary>
        /// Gets the <see cref="ConfigurationItem"/>s associated with <see cref="GroupId"/>.
        /// </summary>
        public IEnumerable<ConfigurationItemViewModel> ConfigurationItems { get; }
    }
}
