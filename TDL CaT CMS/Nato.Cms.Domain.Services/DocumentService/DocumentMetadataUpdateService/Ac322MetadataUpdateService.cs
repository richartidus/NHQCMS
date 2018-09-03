using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService
{
    /// <summary>
    /// Update service for updating the metadata for a <see cref="Ac322Document"/> entity.
    /// </summary>
    public class Ac322MetadataUpdateService : DocumentMetadataUpdateService<Ac322Document>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322MetadataUpdateService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="documentRevisionService">Service for interaction with <see cref="Revision"/> entities.</param>
        /// <param name="permissionChecker">Permission checker for checking permissions.</param>
        public Ac322MetadataUpdateService(UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService, IPermissionChecker permissionChecker)
            : base(unitOfWork, documentRevisionService, permissionChecker)
        {
        }
    }
}
