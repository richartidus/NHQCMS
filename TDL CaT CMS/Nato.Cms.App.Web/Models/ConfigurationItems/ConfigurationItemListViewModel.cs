using System.Collections.Generic;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.ConfigurationItems
{
    /// <summary>
    /// View model for list views of <see cref="ConfigurationItem"/>s.
    /// </summary>
    public class ConfigurationItemListViewModel
    {

        public ConfigurationItemListViewModel(Group group, IEnumerable<ConfigurationItemViewModel> configurationItems, AccountRole? accountRole, bool canManageConfigurationItems)
        {
            GroupId = group.Id;
            GroupName = group.Name;
            ConfigurationItems = configurationItems;
            GroupUserRole = accountRole;
            CanManageConfigurationItems = canManageConfigurationItems;
        }

        /// <summary>
        /// Gets the <see cref="DataStoreEntityBase.Id"/> of the <see cref="Group"/> the <see cref="ConfigurationItems"/> are for.
        /// </summary>
        public int GroupId { get; set;  }

        /// <summary>
        /// Gets the <see cref="Group.Name"/> of the <see cref="Group"/> the <see cref="ConfigurationItems"/> are for.
        /// </summary>
        public string GroupName { get; set;  }

        /// <summary>
        /// Gets or sets role of the user within the group.
        /// </summary>
        public AccountRole? GroupUserRole { get; set; }

        /// <summary>
        /// Gets or sets role of the user within the group.
        /// </summary>
        public bool CanManageConfigurationItems { get; set; }

        /// <summary>
        /// Gets the <see cref="ConfigurationItem"/>s associated with <see cref="GroupId"/>.
        /// </summary>
        public IEnumerable<ConfigurationItemViewModel> ConfigurationItems { get; }
    }
}
