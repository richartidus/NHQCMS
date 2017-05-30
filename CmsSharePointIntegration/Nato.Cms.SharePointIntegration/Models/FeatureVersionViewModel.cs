using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;

namespace Nato.Cms.SharePointIntegration.Models
{
    /// <summary>
    /// View model used when displaying features and their versions.
    /// </summary>
    public class FeatureVersionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FeatureVersionViewModel"/> class.
        /// </summary>
        /// <param name="feature">The feature the model will represent.</param>
        public FeatureVersionViewModel(SPFeatureDefinition feature)
        {
            DisplayName = feature.GetTitle(CultureInfo.InvariantCulture);
            Version = feature.Version.ToString();
            UIVersion = feature.UIVersion;
        }

        /// <summary>
        /// Gets or sets the display name of the feature.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the version number of the feature.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the UI version number of the feature.
        /// </summary>
        public string UIVersion { get; set; }

        /// <summary>
        /// Converts an enumerable of features to view models.
        /// </summary>
        /// <param name="features">The features to convert from.</param>
        /// <returns>View models for passed features.</returns>
        public static IEnumerable<FeatureVersionViewModel> FeaturesToViewModels(
            IEnumerable<SPFeatureDefinition> features)
        {
            return features.Select(feature => new FeatureVersionViewModel(feature));
        }
    }
}
