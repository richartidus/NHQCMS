using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the AccountPermission model object to the database.
    /// </summary>
    internal class AccountPermissionMap : EntityTypeConfiguration<AccountPermission>
    {
        public AccountPermissionMap()
        {
            ToTable(nameof(AccountPermission));

            HasKey(accountPermission => accountPermission.Id);

            // Create index to ensure that permission can only be assigned to an account once.
            Property(accountPermission => accountPermission.AccountId)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("ix_account_permission_unique", 1) { IsUnique = true }));
            Property(accountPermission => accountPermission.Permission)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("ix_account_permission_unique", 2) { IsUnique = true }));
        }
    }
}
