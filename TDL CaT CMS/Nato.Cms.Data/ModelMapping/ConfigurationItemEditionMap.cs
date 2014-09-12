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
    /// EF mappings for the configuration item editions
    /// </summary>
    public class ConfigurationItemEditionMap : EntityTypeConfiguration<ConfigurationItemEdition>
    {
        public ConfigurationItemEditionMap()
        {
            this.HasKey(ciEd => ciEd.Id);
            this.HasRequired(ciEd => ciEd.Name);
            this.HasRequired(ciEd => ciEd.ConfigurationItem);
        }

    }
}
