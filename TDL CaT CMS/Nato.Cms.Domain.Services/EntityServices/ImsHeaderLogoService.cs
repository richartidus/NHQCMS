using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="ImsHeaderLogo"/> entities.
    /// </summary>
    public class ImsHeaderLogoService : BaseDbEntityService<ImsHeaderLogo>
    {
        /// <summary>
        /// File service for interaction with <see cref="ImsHeaderLogo"/> files.
        /// </summary>
        private readonly IImsHeaderLogoFileService _fileService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsHeaderLogoService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="fileService">File service for interaction with <see cref="ImsDocument"/> files.</param>
        public ImsHeaderLogoService(UnitOfWork unitOfWork, IImsHeaderLogoFileService fileService)
            : base(unitOfWork)
        {
            if (fileService == null)
            {
                throw new ArgumentNullException(nameof(fileService), $"File Service cannot be null.");
            }

            _fileService = fileService;
        }

        /// <summary>
        /// Gets header logos for an IMS document type.
        /// </summary>
        /// <param name="documentType">The IMS document type to get the header logos for.</param>
        /// <returns>All header logos for the provided type.</returns>
        public IEnumerable<ImsHeaderLogo> GetImsHeaderLogosForDocumentType(ImsDocumentType documentType)
        {
            return UnitOfWork.GetRepository<ImsHeaderLogo>().Get()
                .Where(imsHeaderLogo => imsHeaderLogo.ImsDocumentType.Id == documentType.Id);
        }
    }
}
