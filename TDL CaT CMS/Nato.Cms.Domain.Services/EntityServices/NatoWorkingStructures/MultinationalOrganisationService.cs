using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures
{
    /// <summary>
    /// Service for <see cref="MultinationalOrganisation"/> entities.
    /// </summary>
    public class MultinationalOrganisationService : DocumentOwnerService<MultinationalOrganisation>, IMultinationalOrganisationService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MultinationalOrganisationService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="sharePointWebService">Service to use when working with SharePoint <see cref="Web"/>s.</param>
        /// <param name="permissionChecker">Permission Checker.</param>
        public MultinationalOrganisationService(
            UnitOfWork unitOfWork,
            ISharePointWebService sharePointWebService,
            PermissionChecker permissionChecker)
            : base(unitOfWork, sharePointWebService, permissionChecker)
        {
        }
    }
}
