using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping information between Account entity type and database
    /// </summary>
    internal class AccountMap : EntityTypeConfiguration<Account>
    {
        public AccountMap()
        {
            ToTable(nameof(Account));

            HasKey(account => account.Id);

            Property(account => account.UserId)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("ix_account_user_group_unique", 1) { IsUnique = true }));

            Property(account => account.GroupId)
                .HasColumnAnnotation(
                    "Index",
                    new IndexAnnotation(new IndexAttribute("ix_account_user_group_unique", 2) { IsUnique = true }));

            Property(account => account.Role)
                .IsRequired();

            Property(account => account.Status)
                .IsRequired();

            Property(account => account.ReceiveEmailActionNotifications)
                .IsRequired();

            Property(account => account.ReceiveEmailInformationNotifications)
                .IsRequired();
        }
    }
}
