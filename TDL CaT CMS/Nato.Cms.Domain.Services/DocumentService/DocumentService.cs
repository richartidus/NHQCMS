using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for interaction with <see cref="Document"/> entities.
    /// </summary>
    public class DocumentService : BaseDbEntityService<Document>, IDocumentService
    {
        /// <summary>
        /// Service for interaction with <see cref="Revision"/> entities in the sharepoint.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="documentRevisionService">The service for interaction with <see cref="Revision"/> entities in the sharepoint.</param>
        public DocumentService(
            UnitOfWork unitOfWork,
            IDocumentRevisionService documentRevisionService)
            : base(unitOfWork)
        {
            _documentRevisionService = documentRevisionService
                ?? throw new ArgumentNullException(nameof(documentRevisionService), "Cannot be null");
        }

        /// <summary>
        /// Method to find and return all of the <see cref="Document"/>(s) that are checked out to the given <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to get all the checked out <see cref="Document"/>(s) for.</param>
        /// <returns>All the <see cref="Document"/>(s) that are checked out to the <see cref="User"/>.</returns>
        public IEnumerable<Document> GetCheckedOutDocumentsForUser(User user)
        {
            user.EnsureNotNull(nameof(user));
            return _documentRevisionService.GetAllCheckedOutToUser(user)
                .Select(revision => revision.Document);
        }
    }
}
