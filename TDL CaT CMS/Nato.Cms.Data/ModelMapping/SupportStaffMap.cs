using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
