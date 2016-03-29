using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps IMSM document type to the database
    /// </summary>
    public class ImsmDocumentMap : EntityTypeConfiguration<ImsmDocument>
    {
        public ImsmDocumentMap()
        {
            ToTable("ImsmDocument");
        }
    }
}
