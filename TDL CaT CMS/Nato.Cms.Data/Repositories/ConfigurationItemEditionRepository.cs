using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for configuration item editions
    /// </summary>
    public class ConfigurationItemEditionRepository:EntityFrameworkRepositoryBase<ConfigurationItemEdition,int>,IConfigurationItemEditionRepository
    {
        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="context">context this repository will use</param>
        public ConfigurationItemEditionRepository(CmsDbContext context) : base(context) { }
    }
}
