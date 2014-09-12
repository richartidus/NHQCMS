using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Handles entity framework mapping for configuration item
    /// </summary>
    public class ConfigurationItemMap : EntityTypeConfiguration<ConfigurationItem>
    {

        public ConfigurationItemMap()
        {
            this.HasKey(ci => ci.Id);
            this.HasRequired(ci => ci.Name);
            this.HasRequired(ci => ci.Abbreviation);
            this.HasRequired(ci => ci.Custodian);
            this.HasRequired(ci => ci.Group);
            this.HasMany(ci => ci.Editions);
        }
    }
}
