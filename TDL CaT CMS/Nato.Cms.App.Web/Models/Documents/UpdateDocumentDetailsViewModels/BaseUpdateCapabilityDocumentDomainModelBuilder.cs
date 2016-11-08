using System;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels
{
    /// <summary>
    /// Base class for constructing a <see cref="CapabilityTeamDocument"/>.
    /// </summary>
    public abstract class BaseUpdateCapabilityDocumentDomainModelBuilder<ViewModel, DomainModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseUpdateCapabilityDocumentDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="releasabilityHelper">Releasability Helper to retrieve a <see cref="Releasability"/> from the view model.</param>
        public BaseUpdateCapabilityDocumentDomainModelBuilder(UnitOfWork unitOfWork, ReleasabilityMembersHelper releasabilityHelper)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit of Work cannot be null.");
            }

            if (releasabilityHelper == null)
            {
                throw new ArgumentNullException(nameof(releasabilityHelper), "Releasability Helper cannot be null.");
            }

            UnitOfWork = unitOfWork;
            ReleasabilityMembersHelper = releasabilityHelper;
        }

        /// <summary>
        /// Gets or sets unit of work for interaction with the database.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; set; }

        /// <summary>
        /// Gets or sets releasability Members Helper for retrieving the correct <see cref="Releasability"/>.
        /// </summary>
        protected ReleasabilityMembersHelper ReleasabilityMembersHelper { get; set; }
    }
}