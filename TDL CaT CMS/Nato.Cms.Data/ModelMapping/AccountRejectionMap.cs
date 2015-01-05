using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping information between AccountRejection entity type and database
    /// </summary>
    class AccountRejectionMap : EntityTypeConfiguration<AccountRejection>
    {
        public AccountRejectionMap()
        {
            ToTable("AccountRejection");
            HasKey(accountRejection => accountRejection.Id);

            Property(accountRejection => accountRejection.RejectorRole)
                .IsRequired();

            Property(accountRejection => accountRejection.Reason)
                .IsRequired();

            HasRequired(accountRejection => accountRejection.Rejector);

            //Makes relationship 1:1.
            HasRequired(accountRejection => accountRejection.Account)
                .WithRequiredDependent(account => account.AccountRejection);
        }
    }
}
