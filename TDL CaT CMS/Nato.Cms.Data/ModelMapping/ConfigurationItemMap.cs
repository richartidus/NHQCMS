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
            this.ToTable("ConfigurationItem");
            
            this.HasKey(ci => ci.Id);
            
            this.Property(ci => ci.Name)
                .IsRequired()
                .HasMaxLength(100);
            this.Property(ci => ci.Abbreviation)
                .IsRequired()
                .HasMaxLength(10);

            Property(ci => ci.Active).IsRequired();
            Property(ci => ci.CiOrder).IsRequired();
            Property(ci => ci.Dormant).IsRequired();

            this.HasRequired(ci => ci.Custodian);
            
            this.HasRequired(ci => ci.Group);
            
            this.HasMany(ci => ci.Editions);
        }
    }
}
