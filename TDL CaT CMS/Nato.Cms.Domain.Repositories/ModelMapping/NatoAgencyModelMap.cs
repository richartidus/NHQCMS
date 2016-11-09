using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for database mappings for the <see cref="NatoAgency"/> object.
    /// </summary>
    public class NatoAgencyModelMap : EntityTypeConfiguration<NatoAgency>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgencyModelMap"/> class.
        /// </summary>
        public NatoAgencyModelMap()
        {
            ToTable("NatoAgency");

            HasRequired(agency => agency.SeniorNatoBody);
            Property(agency => agency.Name)
                .IsRequired()
                .HasMaxLength(NatoAgency.NameMaxLength)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("unique_Name") { IsUnique = true }));
        }
    }
}
