namespace Nato.Cms.SharePoint
{
    /// <summary>
    /// Contains the names of the site template definitions created by the CmsSharePointIntegration project.
    /// Some of these properties may also be referenced by the DocumentMigrationTool project.
    /// </summary>
    public static class SharePointSiteDefinitions
    {
        /// <summary>
        /// Name of the CMS site template definition.
        /// </summary>
        public const string SITE_DEFINITION = "NCMS";

        /// <summary>
        /// Name of the Group Site configuration of the definition.
        /// </summary>
        public const string CONFIGURATION_GROUP_SITE = SITE_DEFINITION + "#0";

        /// <summary>
        /// Name of the Site Collection configuration of the definition.
        /// </summary>
        public const string CONFIGURATION_SITE_COLLECTION = SITE_DEFINITION + "#1";

        /// <summary>
        /// Name of the Top-Level Site configuration of the definition.
        /// </summary>
        public const string CONFIGURATION_TOP_LEVEL_SITE = SITE_DEFINITION + "#2";
    }
}
