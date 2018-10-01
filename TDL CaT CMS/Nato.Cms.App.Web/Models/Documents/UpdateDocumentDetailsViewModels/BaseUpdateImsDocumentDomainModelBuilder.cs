using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels
{
    /// <summary>
    /// Builder for building a the domain model fo the document being updated.
    /// </summary>
    public abstract class BaseUpdateImsDocumentDomainModelBuilder : BaseUpdateDocumentDomainModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseUpdateImsDocumentDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        public BaseUpdateImsDocumentDomainModelBuilder(
            UnitOfWork unitOfWork,
            IClassificationService classificationService,
            IReleasabilityService releasabilityService,
            IImsDocumentService imsDocumentService)
            : base(unitOfWork, new ReleasabilityMembersHelper(unitOfWork))
        {
            ClassificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null");
            ReleasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService), "Cannot be null");
            ImsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
        }

        /// <summary>
        /// Gets the service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        protected IClassificationService ClassificationService { get; private set; }

        /// <summary>
        /// Gets the service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        protected IReleasabilityService ReleasabilityService { get; private set; }

        /// <summary>
        /// Gets the service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        protected IImsDocumentService ImsDocumentService { get; private set; }

        /// <summary>
        /// Resolves the action officers in the <see cref="ImsDocument"/>.
        /// </summary>
        /// <param name="imsDocument">The document to resolve the action officers for.</param>
        /// <param name="updatedActionOfficers">The updated list of action officers.</param>
        /// <returns>The document to update..</returns>
        protected ImsDocument ResolveActionOfficers(
            ImsDocument imsDocument,
            List<User> updatedActionOfficers)
        {
            imsDocument.ActionOfficers = new List<User>();
            imsDocument.ActionOfficers.Clear();

            for (int i = 0; i < updatedActionOfficers.Count; i++)
            {
                if (!imsDocument.ActionOfficers.Contains(updatedActionOfficers.ElementAt(i)))
                {
                    imsDocument.ActionOfficers.Add((updatedActionOfficers.ElementAt(i)));
                }
            }

            return imsDocument;
        }

        /// <summary>
        /// Gets the document to update.
        /// </summary>
        /// <param name="id">The Id of the document to get.</param>
        /// <returns>The document to update.</returns>
        protected ImsDocument GetDocumentToUpdate(int id)
        {
            return ImsDocumentService.Get(id);
        }
    }
}