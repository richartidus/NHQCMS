using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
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
        /// Create a new <see cref="ImsHeaderLogo"/>, and save the related image file.
        /// </summary>
        /// <param name="headerLogo">Header logo to save.</param
        /// <param name="imageFile">Image file to save.</param>
        public void Create(ImsHeaderLogo headerLogo, Stream imageFile)
        {
            using (var transaction = UnitOfWork.GetRepository<ImsHeaderLogo>().BeginTransaction())
            {
                try
                {
                    headerLogo.ImageFileName = $"{Guid.NewGuid().ToString()}.png";
                    Save(headerLogo);
                    _fileService.CreateImsHeaderLogo(headerLogo.ImageFileName, imageFile);

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Update a <see cref="ImsHeaderLogo"/>.
        /// </summary>
        /// <param name="headerLogo">Header logo to update.</param>
        /// <param name="imageFile">Image file for the header logo.</param>
        public void Update(ImsHeaderLogo headerLogo, Stream imageFile)
        {
            using (var transaction = UnitOfWork.GetRepository<ImsHeaderLogo>().BeginTransaction())
            {
                try
                {
                    Save(headerLogo);
                    if (imageFile != null)
                    {
                        _fileService.UpdateImsHeaderLogo(headerLogo.ImageFileName, imageFile);
                    }

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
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

        /// <summary>
        /// Ensures that a <see cref="ImsHeaderLogo"/> is in a valid state to be commited to a data store.
        /// </summary>
        /// <param name="imsHeaderLogo">The header logo to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(ImsHeaderLogo imsHeaderLogo, Dictionary<string, string> modelErrors)
        {
            if (DisplayNameExists(imsHeaderLogo))
            {
                modelErrors.Add(nameof(imsHeaderLogo.DisplayName), $"A Display Name of '{imsHeaderLogo.DisplayName}' already exists.");
            }
        }

        /// <summary>
        /// Ensures that the display name of a <see cref="ImsHeaderLogo"/> is unique.
        /// </summary>
        /// <param name="imsHeaderLogo">The <see cref="ImsHeaderLogo"/>  to ensure is unique.</param>
        /// <returns>Value indicating whether the <see cref="ImsHeaderLogo.DisplayName"/> property is unique.</returns>
        private bool DisplayNameExists(ImsHeaderLogo imsHeaderLogo)
        {
            return UnitOfWork.GetRepository<ImsHeaderLogo>()
                .Get(headerLogo => headerLogo.Id != imsHeaderLogo.Id, true)
                .Any(headerLogo => string.Equals(headerLogo.DisplayName, imsHeaderLogo.DisplayName, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
