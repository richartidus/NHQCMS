using System.Data.Entity;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Repositories.Migrations.Seeders
{
    /// <summary>
    /// Seeder for setting <see cref="DocumentType.CreatePermission"/> on existing data.
    /// </summary>
    internal class UpdateDocumentTypeCreatePermissionSeeder : BaseSeeder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDocumentTypeCreatePermissionSeeder"/> class.
        /// </summary>
        /// <param name="dbContext">Context to seed.</param>
        public UpdateDocumentTypeCreatePermissionSeeder(DbContext dbContext)
            : base(dbContext)
        {
        }

        /// <summary>
        /// Perform the seed actions of the seeder.
        /// </summary>
        public override void Seed()
        {
            // Update CapabilityTeamDocumentTypes.
            // Must be done before PaperDocumentTypes because they inherit from CapabilityTeamDocumentType (otherwise the value
            // set here will override any values already set).
            var capabilityTeamDocumentTypes = DbContext.Set<CapabilityTeamDocumentType>();
            foreach (var capabilityTeamDocumentType in capabilityTeamDocumentTypes)
            {
                capabilityTeamDocumentType.CreatePermission = Permission.ChangeProposalCreate;
            }

            // Update PaperDocumentTypes.
            var paperDocumentTypes = DbContext.Set<PaperDocumentType>();
            foreach (var paperDocumentType in paperDocumentTypes)
            {
                paperDocumentType.CreatePermission = Permission.DocumentsCreateDraftDocuments;
            }

            // Update GeneralDocumentTypes.
            var generalDocumentTypes = DbContext.Set<GeneralDocumentType>();
            foreach (var generalDocumentType in generalDocumentTypes)
            {
                generalDocumentType.CreatePermission = Permission.DocumentsCreateDraftDocuments;
            }

            // Update ImsDocumentTypes.
            var imsDocumentTypes = DbContext.Set<ImsDocumentType>();
            foreach (var imsDocumentType in imsDocumentTypes)
            {
                imsDocumentType.CreatePermission = Permission.CreateDgwmDocument;
            }

            // Commit the changes to the database.
            DbContext.SaveChanges();
        }
    }
}
