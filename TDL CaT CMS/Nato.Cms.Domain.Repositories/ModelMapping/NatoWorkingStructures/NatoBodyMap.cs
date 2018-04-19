using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping.NatoWorkingStructures
{
    /// <summary>
    /// Responsible for database mappings for the <see cref="NatoBody"/> object
    /// </summary>
    public class NatoBodyMap : EntityTypeConfiguration<NatoBody>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBodyMap"/> class.
        /// </summary>
        public NatoBodyMap()
        {
            ToTable(nameof(NatoBody));

            HasMany(natoBody => natoBody.OfficeSymbols);
        }
    }
}
