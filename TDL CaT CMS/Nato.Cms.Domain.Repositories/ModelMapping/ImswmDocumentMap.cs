using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the IMSWM document to database
    /// </summary>
    internal class ImswmDocumentMap : EntityTypeConfiguration<ImswmDocument>
    {
        public ImswmDocumentMap()
        {
            ToTable(nameof(ImswmDocument));
        }
    }
}
