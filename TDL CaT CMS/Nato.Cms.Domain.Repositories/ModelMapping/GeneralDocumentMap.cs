using System.Data.Entity.ModelConfiguration;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.ModelMapping
{
    /// <summary>
    /// Paper for the <see cref="GeneralDocument"/> class.
    /// </summary>
    internal class GeneralDocumentMap : EntityTypeConfiguration<GeneralDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralDocumentMap"/> class.
        /// </summary>
        public GeneralDocumentMap()
        {
            ToTable(nameof(GeneralDocument));
        }
    }
}
