using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Configuration item repository
    /// </summary>
    public class ConfigurationItemRepository:EntityFrameworkRepositoryBase<ConfigurationItem,int>,IConfigurationItemRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="context">Context this object will use</param>
        public ConfigurationItemRepository(CmsDbContext context) : base(context) { }
    }
}
