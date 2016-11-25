using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Mapping object for the <see cref="MilitaryService"/> entity.
    /// </summary>
    internal class MilitaryServiceMap : EntityTypeConfiguration<MilitaryService>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryServiceMap"/> class.
        /// </summary>
        /// <remarks>
        /// The <see cref="MilitaryService.Name"/> and <see cref="MilitaryService.Abbreviation"/>
        /// properties are required.
        /// </remarks>
        public MilitaryServiceMap()
        {
            ToTable(nameof(MilitaryService));

            HasKey(service => service.Id);

            Property(service => service.Name)
                .HasMaxLength(MilitaryService.NameMaxLength)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .IsRequired();

            Property(service => service.Abbreviation)
                .HasMaxLength(MilitaryService.AbbreviationLength)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Abbreviation") { IsUnique = true }))
                .IsRequired();
        }
    }
}
