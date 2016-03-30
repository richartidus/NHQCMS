using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Contains mapping information between the database and the NatoRankTitle model
    /// </summary>
    internal class NatoRankTitleMap : EntityTypeConfiguration<NatoRankTitle>
    {
        public NatoRankTitleMap()
        {
            ToTable("NatoRankTitle");
            HasKey(natoRankTitle => natoRankTitle.Id);

            Property(natoRankTitle => natoRankTitle.Name)
                .IsRequired()
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }))
                .HasMaxLength(NatoRankTitle.NAME_MAX_LENGTH);
        }
    }
}
