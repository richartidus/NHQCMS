using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService
{
    /// <summary>
    /// Update service for updating the metadata for a <see cref="ImswmDocument"/> entity.
    /// </summary>
    public class ImswmMetadataUpdateService : DocumentMetadataUpdateService<ImswmDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImswmMetadataUpdateService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="documentRevisionService">Service for interaction with <see cref="Revision"/> entities.</param>
        /// <param name="permissionChecker">Permission checker for checking permissions.</param>
        public ImswmMetadataUpdateService(UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService, IPermissionChecker permissionChecker)
            : base(unitOfWork, documentRevisionService, permissionChecker)
        {
        }
    }
}
