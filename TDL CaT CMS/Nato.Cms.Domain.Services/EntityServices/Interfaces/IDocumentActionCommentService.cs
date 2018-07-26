using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface service for interaction with <see cref="DocumentActionComment"/> entities.
    /// </summary>
    public interface IDocumentActionCommentService : IBaseDbEntityService<DocumentActionComment>
    {
        /// <summary>
        /// Gets the <see cref="DocumentActionComment"/>s for the given <see cref="ImsDocument"/> Id.
        /// </summary>
        /// <param name="documentId">The Id of the <see cref="ImsDocument"/> to get all the <see cref="DocumentActionComment"/>s from.</param>
        /// <returns>The <see cref="DocumentActionComment"/>s for the given <see cref="ImsDocument"/>.</returns>
        List<DocumentActionComment> GetComments(int documentId);
    }
}
