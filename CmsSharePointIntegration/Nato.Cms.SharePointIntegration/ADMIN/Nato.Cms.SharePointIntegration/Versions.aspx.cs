using System;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Administration;
using System.Linq;
using Nato.Cms.SharePointIntegration.Models;
using System.Collections.Generic;

namespace Nato.Cms.SharePointIntegration.Layouts.Nato.Cms.SharePointIntegration
{
    /// <summary>
    /// Code behind the Versions.aspx page.
    /// </summary>
    public partial class Versions : LayoutsPageBase
    {
        /// <summary>
        /// Model holding feature version information.
        /// </summary>
        public IEnumerable<FeatureVersionViewModel> Model { get; set; }

        /// <summary>
        /// Event handler for page load.
        /// </summary>
        /// <param name="sender">Object raising the event.</param>
        /// <param name="e">Event arguments.</param>
        protected void Page_Load(object sender, EventArgs e)
        {
            var installedFeatures = SPFarm.Local.FeatureDefinitions
                .Where(feature => feature.DisplayName.Contains("Nato.Cms.SharePointIntegration_"))
                .OrderBy(feature => feature.DisplayName);
            Model = FeatureVersionViewModel.FeaturesToViewModels(installedFeatures);
        }
    }
}
