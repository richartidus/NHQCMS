using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Configures the mapping between the <see cref="OfficeSymbol"/> domain object and the database.
    /// </summary>
    internal class OfficeSymbolMap : EntityTypeConfiguration<OfficeSymbol>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OfficeSymbolMap"/> class.
        /// </summary>
        public OfficeSymbolMap()
        {
            ToTable(nameof(OfficeSymbol));

            HasKey(officeSymbol => officeSymbol.Id);

            HasMany(officeSymbol => officeSymbol.NatoBodies);

            Property(officeSymbol => officeSymbol.Name)
                .IsRequired()
                .HasMaxLength(OfficeSymbol.NameMaxLength)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }));
        }
    }
}
