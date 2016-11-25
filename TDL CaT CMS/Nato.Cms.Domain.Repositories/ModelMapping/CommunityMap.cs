using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Contains mapping information between the database and the Community model
    /// </summary>
    internal class CommunityMap : EntityTypeConfiguration<Community>
    {
        public CommunityMap()
        {
            ToTable(nameof(Community));

            HasKey(community => community.Id);

            Property(community => community.Name)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(60);

            Property(community => community.Abbreviation)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Abbreviation") { IsUnique = true }))
                .HasMaxLength(Community.ABBREVIATION_MAX_LENGTH);
        }
    }
}
