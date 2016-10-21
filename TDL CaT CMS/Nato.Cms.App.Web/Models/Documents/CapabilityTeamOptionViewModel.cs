using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model for a capability team option in a select list.
    /// </summary>
    public class CapabilityTeamOptionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityTeamOptionViewModel"/> class.
        /// </summary>
        /// <param name="capabilityTeam">Capability team the option is for.</param>
        public CapabilityTeamOptionViewModel(Group capabilityTeam)
        {
            if (capabilityTeam == null)
            {
                throw new ArgumentNullException(nameof(capabilityTeam));
            }

            Id = capabilityTeam.Id;
            Name = capabilityTeam.Name;
        }

        /// <summary>
        /// Gets the <see cref="DataStoreEntityBase.Id"/> for the capability team option.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the <see cref="Group.Name"/> for the capability team option.
        /// </summary>
        public string Name { get; private set; }
    }
}