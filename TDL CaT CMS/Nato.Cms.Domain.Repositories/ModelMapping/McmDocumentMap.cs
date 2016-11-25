using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps MCM document to the database
    /// </summary>
    internal class McmDocumentMap : EntityTypeConfiguration<McmDocument>
    {
        public McmDocumentMap()
        {
            ToTable(nameof(McmDocument));
        }
    }
}
