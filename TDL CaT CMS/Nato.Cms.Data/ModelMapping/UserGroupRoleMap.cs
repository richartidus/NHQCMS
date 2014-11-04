using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping information between UserGroupRole entity type and database
    /// </summary>
    class UserGroupRoleMap : EntityTypeConfiguration<UserGroupRole>
    {
        public UserGroupRoleMap()
        {
            ToTable("UserGroupRole");
            HasKey(ugr => ugr.Id);

            Property(ugr => ugr.Role)
                .IsRequired();
        }
    }
}
