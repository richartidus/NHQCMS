using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService
{
    /// <summary>
    /// Class for updating the metadata for a <see cref="Paper"/> entity.
    /// </summary>
    public class PaperMetadataUpdateService : CapabilityTeamMetadataUpdateService<Paper>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PaperMetadataUpdateService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentRevisionService">Service for interacting with SharePoint Revision files.</param>
        /// <param name="permissionChecker">Permission checker for checking permissions.</param>
        public PaperMetadataUpdateService(UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService, IPermissionChecker permissionChecker)
            : base(unitOfWork, documentRevisionService, permissionChecker)
        {
        }
    }
}
