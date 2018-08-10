using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Filters.DocumentResolver
{
    /// <summary>
    /// Gets the <see cref="ImsDocument"/> from the Id.
    /// </summary>
    internal class ImsDocumentResolver
    {
        /// <summary>
        /// The unit of work to get the document.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentResolver"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work.</param>
        public ImsDocumentResolver(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null");
        }

        /// <summary>
        /// Method for getting an <see cref="ImsDocument"/> to check if the user is an action officer for that document.
        /// </summary>
        /// <param name="sourceObjectId">The Id of the document to get.</param>
        /// <returns>n <see cref="ImsDocument"/>.</returns>
        public ImsDocument GetImsDocument(int sourceObjectId)
        {
            var document = _unitOfWork.GetRepository<ImsDocument>()
                .Get(sourceObjectId);

            return document;
        }
    }
}