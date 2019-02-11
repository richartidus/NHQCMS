using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Database mapping information for <see cref="UserSession"/>.
    /// </summary>
    internal class UserSessionMap : EntityTypeConfiguration<UserSession>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserSessionMap"/> class.
        /// </summary>
        public UserSessionMap()
        {
            ToTable(nameof(UserSession));
            HasRequired(session => session.User);
        }
    }
}
