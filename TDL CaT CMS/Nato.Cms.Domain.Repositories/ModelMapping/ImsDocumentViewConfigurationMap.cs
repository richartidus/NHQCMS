using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Maps the DocumentArchive model to the database structure.
    /// </summary>
    internal class ImsDocumentViewConfigurationMap : EntityTypeConfiguration<ImsDocumentViewConfiguration>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentViewConfigurationMap"/> class.
        /// </summary>
        public ImsDocumentViewConfigurationMap()
        {
            ToTable(nameof(ImsDocumentViewConfiguration));
            HasKey(archive => archive.Id);
            HasRequired(archive => archive.Document);
        }
    }
}
