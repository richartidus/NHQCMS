using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;


namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for configuration item editions
    /// </summary>
    public class ConfigurationItemEditionRepository:GenericRepository<ConfigurationItemEdition>,IConfigurationItemEditionRepository
    {
        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="context">context this repository will use</param>
        public ConfigurationItemEditionRepository(CmsDbContext context) : base(context) { }
    }
}
