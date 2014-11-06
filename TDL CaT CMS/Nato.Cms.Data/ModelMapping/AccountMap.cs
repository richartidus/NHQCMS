using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.Infrastructure.Annotations;
using System.Data.Entity.ModelConfiguration;

namespace Nato.Cms.Data.ModelMapping
{
    /// <summary>
    /// Responsible for containing mapping information between Account entity type and database
    /// </summary>
    class AccountMap : EntityTypeConfiguration<Account>
    {
        public AccountMap()
        {
            ToTable("Account");
            HasKey(account => account.Id);

            Property(account => account.Role)
                .IsRequired();

            Property(account => account.Status)
                .IsRequired();
        }
    }
}
