using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for database mappings for the <see cref="AdditionalAccountRole"/> object.
    /// </summary>
    public class AdditionalAccountRoleMap : EntityTypeConfiguration<AdditionalAccountRole>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AdditionalAccountRoleMap"/> class.
        /// </summary>
        public AdditionalAccountRoleMap()
        {
            ToTable(nameof(AdditionalAccountRole));

            HasMany(additionalAccountRole => additionalAccountRole.Accounts);
        }
    }
}
