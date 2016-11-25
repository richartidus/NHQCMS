using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Handles entity framework mapping for configuration item
    /// </summary>
    public class ConfigurationItemMap : EntityTypeConfiguration<ConfigurationItem>
    {
        public ConfigurationItemMap()
        {
            ToTable(nameof(ConfigurationItem));

            HasKey(ci => ci.Id);

            Property(ci => ci.Name)
                .IsRequired()
                .HasMaxLength(100);
            Property(ci => ci.Abbreviation)
                .IsRequired()
                .HasMaxLength(10);

            Property(ci => ci.Active).IsRequired();
            Property(ci => ci.CiOrder).IsRequired();
            Property(ci => ci.Dormant).IsRequired();

            HasRequired(ci => ci.Custodian);

            HasRequired(ci => ci.Group);

            HasMany(ci => ci.Editions);
        }
    }
}
