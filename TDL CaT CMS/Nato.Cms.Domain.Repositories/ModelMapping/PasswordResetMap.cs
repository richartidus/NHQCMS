using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Model Mapping for <see cref="PasswordReset"/>.
    /// </summary>
    public class PasswordResetMap : EntityTypeConfiguration<PasswordReset>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PasswordResetMap"/> class.
        /// </summary>
        public PasswordResetMap()
        {
            ToTable(nameof(PasswordReset));

            HasKey(c => c.Id);
            Property(c => c.Key).IsRequired();
            Property(c => c.DateTime).IsRequired();
        }
    }
}
