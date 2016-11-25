using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// EF mappings for the configuration item editions
    /// </summary>
    public class ConfigurationItemEditionMap : EntityTypeConfiguration<ConfigurationItemEdition>
    {
        public ConfigurationItemEditionMap()
        {
            ToTable(nameof(ConfigurationItemEdition));

            HasKey(ciEd => ciEd.Id);
            Property(ciEd => ciEd.Name)
                .IsRequired()
                .HasMaxLength(100);
            HasRequired(ciEd => ciEd.ConfigurationItem);
            Property(cie => cie.Active).IsRequired();
            Property(cie => cie.CurrentBaseline).IsRequired();
            Property(cie => cie.StatusOrder).IsRequired();
        }
    }
}
