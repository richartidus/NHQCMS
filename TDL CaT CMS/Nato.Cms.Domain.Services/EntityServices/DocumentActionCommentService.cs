using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="DocumentActionComment"/> entities.
    /// </summary>
    public class DocumentActionCommentService : BaseDbEntityService<DocumentActionComment>, IDocumentActionCommentService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentActionCommentService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public DocumentActionCommentService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Gets the <see cref="DocumentActionComment"/>s for the given <see cref="ImsDocument"/> Id.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="ImsDocument"/> to get all the <see cref="DocumentActionComment"/>s from.</param>
        /// <returns>The <see cref="DocumentActionComment"/>s for the given <see cref="ImsDocument"/>.</returns>
        public List<DocumentActionComment> GetComments(int documentId)
        {
            return GetAll()
                .Where(x => x.Document.Id == documentId)
                .ToList();
        }
    }
}
