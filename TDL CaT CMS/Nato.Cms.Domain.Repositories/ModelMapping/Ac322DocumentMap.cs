using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps <see cref="Ac322Document"/> to the database structure.
    /// </summary>
    internal class Ac322DocumentMap : EntityTypeConfiguration<Ac322Document>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentMap"/> class.
        /// </summary>
        public Ac322DocumentMap()
        {
            ToTable("AC322");

            // AC/322 documents can reference many other documents.
            // A document can be referenced by many AC/322 documents.
            // Table name is manually specified to prevent conflicts with Annexes and Enclosures.
            HasMany(ac322Document => ac322Document.References)
                .WithMany()
                .Map(mappingConfiguration => mappingConfiguration
                    .ToTable("AC322References"));
        }
    }
}
