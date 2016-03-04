using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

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
            ToTable("MilitaryService");
            HasKey(service => service.Id);

            Property(service => service.Name)
                .IsRequired();

            Property(service => service.Abbreviation)
                .HasMaxLength(MilitaryService.AbbreviationLength)
                .IsRequired();
        }
    }
}
