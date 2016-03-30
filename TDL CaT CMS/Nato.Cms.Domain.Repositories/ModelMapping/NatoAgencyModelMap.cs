using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for database mappings for the <see cref="NatoAgency"/> object.
    /// </summary>
    public class NatoAgencyModelMap : EntityTypeConfiguration<NatoAgency>
    {
        public NatoAgencyModelMap()
        {
            ToTable("NatoAgency");
            Property(agency => agency.SeniorNatoBodyId)
                .IsRequired();
            Property(agency => agency.Name)
                .IsRequired()
                .HasMaxLength(NatoWorkingStructureEntity.NAME_MAX_LENGTH)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }));
        }
    }
}
