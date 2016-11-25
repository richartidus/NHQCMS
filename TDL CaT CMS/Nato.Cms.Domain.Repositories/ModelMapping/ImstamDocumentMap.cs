using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the Imstam document model to the database structure
    /// </summary>
    internal class ImstamDocumentMap : EntityTypeConfiguration<ImstamDocument>
    {
        /// <summary>
        /// Maps the Istam document model to the database structure
        /// </summary>
        public ImstamDocumentMap()
        {
            ToTable(nameof(ImstamDocument));
        }
    }
}
