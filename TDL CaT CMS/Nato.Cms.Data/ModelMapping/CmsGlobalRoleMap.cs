using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    class CmsGlobalRoleMap : EntityTypeConfiguration<CmsGlobalRole>
    {
        public CmsGlobalRoleMap()
        {
            ToTable("CmsGlobalRole");
            HasKey(role => role.Id);

            Property(role => role.UserId)
                .IsOptional();

            Property(role => role.Role)
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("ix_cmswiderole_user_role_unique", 1) { IsUnique = true }));

            Property(role => role.UserId)
                .HasColumnAnnotation("Index", new IndexAnnotation(new IndexAttribute("ix_cmswiderole_user_role_unique", 2) { IsUnique = true }));

        }
    }
}
