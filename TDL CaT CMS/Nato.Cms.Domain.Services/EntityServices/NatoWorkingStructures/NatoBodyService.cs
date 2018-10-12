using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures
{
    /// <summary>
    /// Service for <see cref="NatoBody"/> entities.
    /// </summary>
    public class NatoBodyService : DocumentOwnerService<NatoBody>, INatoBodyService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBodyService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="permissionChecker">Permission checker.</param>
        public NatoBodyService(
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            PermissionChecker permissionChecker)
            : base(unitOfWork, sharePointWebService, permissionChecker)
        {
        }
    }
}
