using Nato.Cms.Models.Domain;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;


namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Configuration item repository
    /// </summary>
    public class ConfigurationItemRepository:EntityFrameworkRepositoryBase<ConfigurationItem>,IConfigurationItemRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="context">Context this object will use</param>
        public ConfigurationItemRepository(CmsDbContext context) : base(context) { }
    }
}
