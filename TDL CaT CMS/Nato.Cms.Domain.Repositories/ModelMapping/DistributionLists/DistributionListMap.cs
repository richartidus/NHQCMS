using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.DistributionLists;

namespace Nato.Cms.Domain.Repositories.ModelMapping.DistributionLists
{
    /// <summary>
    /// Configures the mapping between the <see cref="DistributionList"/> domain object and the database.
    /// </summary>
    internal class DistributionListMap : EntityTypeConfiguration<DistributionList>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionListMap"/> class.
        /// </summary>
        public DistributionListMap()
        {
            ToTable(nameof(DistributionList));

            Property(distributionList => distributionList.Name)
                .IsRequired()
                .HasMaxLength(DistributionList.NameMaxLength)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }));

            HasMany(distributionList => distributionList.Users)
                .WithMany();
        }
    }
}
