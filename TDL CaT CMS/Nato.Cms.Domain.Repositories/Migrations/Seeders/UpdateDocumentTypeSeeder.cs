using System.Data.Entity;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder for updating document types.
    /// </summary>
    internal class UpdateDocumentTypeSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDocumentTypeSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Context to seed.</param>
        public UpdateDocumentTypeSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            // Update information paper.
            var informationPaper = DbContext.Set<DocumentType>().Single(documentType => documentType.Name == "Information Paper");
            informationPaper.AllowAllCreate = true;

            // Update presentation.
            var presentation = DbContext.Set<DocumentType>().Single(documentType => documentType.Name == "Presentation");
            presentation.AllowAllCreate = true;

            // Commit the changes to the database.
            DbContext.SaveChanges();
        }
    }
}
