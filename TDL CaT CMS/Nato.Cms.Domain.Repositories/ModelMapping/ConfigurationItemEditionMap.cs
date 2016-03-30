using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// EF mappings for the configuration item editions
    /// </summary>
    public class ConfigurationItemEditionMap : EntityTypeConfiguration<ConfigurationItemEdition>
    {
        public ConfigurationItemEditionMap()
        {
            ToTable("ConfigurationItemEdition");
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
