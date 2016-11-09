using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for database mappings for the <see cref="NatoBody"/> object
    /// </summary>
    public class NatoBodyMap : EntityTypeConfiguration<NatoBody>
    {
        public NatoBodyMap()
        {
            ToTable("NatoBody");
        }
    }
}
