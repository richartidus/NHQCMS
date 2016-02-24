using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.ModelMapping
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
