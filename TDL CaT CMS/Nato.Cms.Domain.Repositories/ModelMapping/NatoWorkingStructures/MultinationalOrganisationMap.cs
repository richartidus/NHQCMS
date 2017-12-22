using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping.NatoWorkingStructures
{
    /// <summary>
    /// Responsible for database mappings for the <see cref="MultinationalOrganisation"/> object
    /// </summary>
    internal class MultinationalOrganisationMap : EntityTypeConfiguration<MultinationalOrganisation>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MultinationalOrganisationMap"/> class.
        /// </summary>
        public MultinationalOrganisationMap()
        {
            ToTable(nameof(MultinationalOrganisation));
        }
    }
}
