using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping.NatoWorkingStructures
{
    /// <summary>
    /// Configures the mapping between the <see cref="NatoWorkingStructure"/> domain object and the database.
    /// </summary>
    internal class NatoWorkingStructureMap : EntityTypeConfiguration<NatoWorkingStructure>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoWorkingStructureMap"/> class.
        /// </summary>
        public NatoWorkingStructureMap()
        {
            ToTable(nameof(NatoWorkingStructure));

            Property(entity => entity.Name)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(NatoWorkingStructure.NameMaxLength);
        }
    }
}
