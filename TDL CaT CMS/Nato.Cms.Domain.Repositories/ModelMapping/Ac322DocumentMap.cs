using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the AC322 document model to the database structure
    /// </summary>
    internal class Ac322DocumentMap : EntityTypeConfiguration<Ac322Document>
    {
        /// <summary>
        /// Maps the AC322 document model to the database structure
        /// </summary>
        public Ac322DocumentMap()
        {
            ToTable("AC322");

            HasMany(ac322Document => ac322Document.References)
                .WithMany()
                .Map(mappingConfiguration => mappingConfiguration
                    .ToTable("AC322References"));
        }
    }
}
