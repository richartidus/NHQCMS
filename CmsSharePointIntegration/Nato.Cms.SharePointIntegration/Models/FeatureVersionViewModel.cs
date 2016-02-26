using Microsoft.SharePoint.Administration;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Nato.Cms.SharePointIntegration.Models
{
    public class FeatureVersionViewModel
    {
        public FeatureVersionViewModel(SPFeatureDefinition feature)
        {
            DisplayName = feature.GetTitle(CultureInfo.InvariantCulture);
            Version = feature.Version.ToString();
        }

        /// <summary>
        /// Gets or sets the display name of the feature.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the version number of the feature.
        /// </summary>
        public string Version { get; set; }

        public static IEnumerable<FeatureVersionViewModel> FeaturesToViewModels(
            IEnumerable<SPFeatureDefinition> features)
        {
            return features.Select(feature => new FeatureVersionViewModel(feature));
        }
    }
}
