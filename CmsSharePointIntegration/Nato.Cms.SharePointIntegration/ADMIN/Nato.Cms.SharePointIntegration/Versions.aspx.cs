using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;
using Nato.Cms.SharePointIntegration.Models;

namespace Nato.Cms.SharePointIntegration.Layouts.Nato.Cms.SharePointIntegration
{
    /// <summary>
    /// Code behind the Versions.aspx page.
    /// </summary>
    public partial class Versions : LayoutsPageBase
    {
        /// <summary>
        /// Gets or sets the model holding feature version information.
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
