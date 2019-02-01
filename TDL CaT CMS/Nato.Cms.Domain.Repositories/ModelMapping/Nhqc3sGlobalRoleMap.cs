using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    internal class Nhqc3sGlobalRoleMap : EntityTypeConfiguration<Nhqc3sGlobalRole>
    {
        public Nhqc3sGlobalRoleMap()
        {
            ToTable(nameof(Nhqc3sGlobalRole));

            HasKey(role => role.Id);

            Property(role => role.UserId)
                .IsOptional();

            Property(role => role.Role)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("ix_cmswiderole_user_role_unique", 1) { IsUnique = true }));

            Property(role => role.UserId)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("ix_cmswiderole_user_role_unique", 2) { IsUnique = true }));
        }
    }
}
