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
                .HasMaxLength(ConfigurationItem.NameMaxLength);
            Property(ci => ci.Abbreviation)
                .IsRequired()
                .HasMaxLength(ConfigurationItem.AbbreviationMaxLength);

            HasOptional(ci => ci.CustodianUser);

            HasOptional(ci => ci.CustodianNation);

            HasRequired(ci => ci.Group);

            HasMany(ci => ci.Editions);
        }
    }
}
