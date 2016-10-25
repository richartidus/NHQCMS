using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Nato.Cms.SharePointIntegration.Upgrades
{
    /// <summary>
    /// Interface that upgrade actions must implement.
    /// </summary>
    public interface IUpgradeAction
    {
        /// <summary>
        /// Performs the upgrade action.
        /// </summary>
        /// <param name="properties">Properties realted to the event that triggered the upgrade action.</param>
        /// <param name="parameters">List of parameters to use in the upgrade action.</param>
        void Upgrade(SPFeatureReceiverProperties properties, IDictionary<string, string> parameters);
    }
}
