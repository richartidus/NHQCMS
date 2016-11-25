using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps IMSM document type to the database
    /// </summary>
    public class ImsmDocumentMap : EntityTypeConfiguration<ImsmDocument>
    {
        public ImsmDocumentMap()
        {
            ToTable(nameof(ImsmDocument));
        }
    }
}
