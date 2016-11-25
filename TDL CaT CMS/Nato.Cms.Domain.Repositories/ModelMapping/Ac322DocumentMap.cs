using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps <see cref="Ac322Document"/> to the database structure.
    /// </summary>
    internal class Ac322DocumentMap : EntityTypeConfiguration<Ac322Document>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentMap"/> class.
        /// </summary>
        public Ac322DocumentMap()
        {
            ToTable(nameof(Ac322Document));
        }
    }
}
