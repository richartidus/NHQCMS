using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoOrganisations;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for database mappings for the <see cref="SupportStaff"/> object.
    /// </summary>
    public class SupportStaffMap : EntityTypeConfiguration<SupportStaff>
    {
        public SupportStaffMap()
        {
            ToTable("SupportStaff");
        }
    }
}
