using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping.NatoWorkingStructures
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
        }
    }
}
