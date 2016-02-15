using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class GlobalPermissionMap : EntityTypeConfiguration<GlobalPermission>
    {
        public GlobalPermissionMap()
        {
            ToTable("GlobalPermission");

            HasKey(globalPermission => globalPermission.Id);

            // Create index to ensure that permission can only be assigned to a role once.
            Property(globalPermission => globalPermission.Role)
                .HasColumnAnnotation(
                    "Index", 
                    new IndexAnnotation(new IndexAttribute("ix_role_permission_unique", 1) { IsUnique = true }));
            Property(globalPermission => globalPermission.Permission)
                .HasColumnAnnotation(
                    "Index", 
                    new IndexAnnotation(new IndexAttribute("ix_role_permission_unique", 2) { IsUnique = true }));
        }
    }
}
