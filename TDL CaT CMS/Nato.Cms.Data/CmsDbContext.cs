using Nato.Cms.Data.ModelMapping;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Db context specific to the CMS application
    /// </summary>
    public class CmsDbContext : DbContext
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionName">Name of the connection in the web.config</param>
        public CmsDbContext(string connectionName) : base(connectionName) { }

        /// <summary>
        /// Override of the parent OnModelCreating method
        /// </summary>
        /// <param name="modelBuilder">Model Builder</param>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new NationMap());
            modelBuilder.Configurations.Add(new CommunityMap());
            modelBuilder.Configurations.Add(new ClassificationMap());
            modelBuilder.Configurations.Add(new GroupMapping());
            modelBuilder.Configurations.Add(new ReleasabilityMap());
            modelBuilder.Configurations.Add(new ConfigurationItemMap());
            modelBuilder.Configurations.Add(new ConfigurationItemEditionMap());
            modelBuilder.Configurations.Add(new MeetingModelMap());
        }
    }
}
