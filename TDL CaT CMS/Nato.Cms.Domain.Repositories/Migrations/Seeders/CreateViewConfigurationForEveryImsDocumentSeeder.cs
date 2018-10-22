using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder that creates <see cref="ImsDocumentViewConfiguration"/>s for every <see cref="ImsDocument"/>.
    /// </summary>
    internal class CreateViewConfigurationForEveryImsDocumentSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateViewConfigurationForEveryImsDocumentSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Database context to check.</param>
        public CreateViewConfigurationForEveryImsDocumentSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the operations of the seeder.
        /// </summary>
        public override void Seed()
        {
            // Get all view configurations.
            var viewConfigurationIds = DbContext
                .Set<ImsDocumentViewConfiguration>()
                .Select(config => config.Document.Id)
                .ToList();

            // Get all documents without view configurations.
            var imsDocuments = DbContext
                .Set<ImsDocument>()
                .Where(document => viewConfigurationIds.Contains(document.Id) == false)
                .ToList();

            // Create view configurations for the ImsDocuments that don't have them.
            foreach (var document in imsDocuments)
            {
                DbContext.Set<ImsDocumentViewConfiguration>().Add(new ImsDocumentViewConfiguration(document));
            }

            // Save changes.
            DbContext.SaveChanges();
        }
    }
}
