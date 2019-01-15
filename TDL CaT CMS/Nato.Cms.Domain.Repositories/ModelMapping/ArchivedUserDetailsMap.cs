using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps <see cref="ArchivedUserDetails"/> to the database structure.
    /// </summary>
    internal class ArchivedUserDetailsMap : EntityTypeConfiguration<ArchivedUserDetails>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArchivedUserDetailsMap"/> class.
        /// </summary>
        public ArchivedUserDetailsMap()
        {
            ToTable(nameof(ArchivedUserDetails));
            HasRequired(a => a.ArchivedUserEntity);
        }
    }
}
