using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping.NatoWorkingStructures
{
    /// <summary>
    /// Responsible for database mappings for the <see cref="NatoAgency"/> object.
    /// </summary>
    public class NatoAgencyMap : EntityTypeConfiguration<NatoAgency>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgencyMap"/> class.
        /// </summary>
        public NatoAgencyMap()
        {
            ToTable(nameof(NatoAgency));

            HasRequired(agency => agency.SeniorNatoBody);
        }
    }
}
