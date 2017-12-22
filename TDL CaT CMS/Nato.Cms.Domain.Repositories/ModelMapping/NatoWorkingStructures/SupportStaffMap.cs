using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Repositories.ModelMapping.NatoWorkingStructures
{
    /// <summary>
    /// Responsible for database mappings for the <see cref="SupportStaff"/> object.
    /// </summary>
    public class SupportStaffMap : EntityTypeConfiguration<SupportStaff>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaffMap"/> class.
        /// </summary>
        public SupportStaffMap()
        {
            ToTable(nameof(SupportStaff));
        }
    }
}
