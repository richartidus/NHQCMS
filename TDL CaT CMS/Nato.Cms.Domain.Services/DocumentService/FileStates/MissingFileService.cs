using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.SharePointServices;

namespace Nato.Cms.Domain.Services.DocumentService.FileStates
{
    /// <summary>
    /// Service for working with missing files between the CMS and SharePoint.
    /// </summary>
    public class MissingFileService : IMissingFileService
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service to use when working with SharePoint <see cref="Microsoft.SharePoint.Client.Web"/>s.
        /// </summary>
        private readonly ISharePointWebService _sharePointWebService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MissingFileService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="sharePointWebService">
        /// Service to use when working with SharePoint <see cref="Microsoft.SharePoint.Client.Web"/>s.
        /// </param>
        public MissingFileService(UnitOfWork unitOfWork, ISharePointWebService sharePointWebService)
        {
            _unitOfWork = unitOfWork;
            _sharePointWebService = sharePointWebService;
        }

        /// <summary>
        /// Finds missing files for <see cref="Revision"/>s that belong to a <see cref="Group"/>.
        /// </summary>
        /// <param name="group"><see cref="Group"/> to find missing files in.</param>
        /// <returns>Model containing results of the missing file search.</returns>
        public MissingFileStates GetMissingFileStates(Group group)
        {
            var missingFileBuilder = new MissingFileStatesBuilder(_unitOfWork, _sharePointWebService);

            return missingFileBuilder
                .SetGroup(group)
                .Build();
        }
    }
}
