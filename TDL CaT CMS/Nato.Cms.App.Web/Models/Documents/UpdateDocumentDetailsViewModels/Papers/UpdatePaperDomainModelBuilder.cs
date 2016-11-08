using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Papers
{
    /// <summary>
    /// Builder for constructing <see cref="Paper"/> entities, from a <see cref="UpdatePaperDetailsViewModel"/>.
    /// </summary>
    public class UpdatePaperDomainModelBuilder : BaseUpdateCapabilityDocumentDomainModelBuilder
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdatePaperDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="releasabilityHelper">Releasability Helper to retrieve a <see cref="Releasability"/> from the view model.</param>
        public UpdatePaperDomainModelBuilder(UnitOfWork unitOfWork, ReleasabilityMembersHelper releasabilityHelper)
            : base
            (unitOfWork, releasabilityHelper)
        {
        }
    }
}