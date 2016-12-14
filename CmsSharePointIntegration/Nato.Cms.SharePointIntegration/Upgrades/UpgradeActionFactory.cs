using System;
using Nato.Cms.SharePointIntegration.Upgrades.Actions;

namespace Nato.Cms.SharePointIntegration.Upgrades
{
    /// <summary>
    /// Factory to get the correct instance of <see cref="IUpgradeAction"/> based on an upgrade action name.
    /// </summary>
    public static class UpgradeActionFactory
    {
        /// <summary>
        /// Gets the correct <see cref="IUpgradeAction"/> for the passed name.
        /// </summary>
        /// <param name="upgradeActionName">
        /// Name of the upgrade action to determine <see cref="IUpgradeAction"/> from.
        /// </param>
        /// <returns><see cref="IUpgradeAction"/> for the provided name.</returns>
        public static IUpgradeAction GetUpgradeAction(string upgradeActionName)
        {
            switch (upgradeActionName)
            {
                case "SetAddresseeOptional":
                    return new SetAddresseeOptional();
                case "SetSilenceProcedureOptional":
                    return new SetSilenceProcedureOptional();
                case "AddSilenceProcedureToAc322":
                    return new AddSilenceProcedureToAc322();
                case "SetMeetingOptional":
                    return new SetMeetingOptional();
                default:
                    throw new NotImplementedException($"Upgrade action '{upgradeActionName}' not implemented.");
            }
        }
    }
}
