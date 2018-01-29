using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService.MeetingDocumentAssociation.Models
{
    /// <summary>
    /// Builder for constructing a <see cref="PaperDocumentAssociationModel"/>.
    /// </summary>
    public class PaperDocumentAssociationModelBuilder : BaseDocumentAssociationModelBuilder<PaperDocumentAssociationModelBuilder>
    {
        /// <summary>
        /// The <see cref="PaperDocumentType"/> for the document.
        /// </summary>
        private PaperDocumentType _paperDocumentType;

        /// <summary>
        /// The <see cref="DocumentOwner"/> for the document.
        /// </summary>
        private DocumentOwner _documentOwner;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaperDocumentAssociationModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public PaperDocumentAssociationModelBuilder(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Sets the <see cref="PaperDocumentType"/> Id.
        /// </summary>
        /// <param name="documentTypeId">The Id of the <see cref="PaperDocumentType"/>.</param>
        /// <returns>Builder with the <see cref="PaperDocumentType"/> set.</returns>
        public PaperDocumentAssociationModelBuilder WithPaperDocumentTypeId(int documentTypeId)
        {
            _paperDocumentType = UnitOfWork.GetRepository<PaperDocumentType>().Get(documentTypeId);
            return this;
        }

        /// <summary>
        /// Sets the <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="documentOwner">The <see cref="DocumentOwner"/>.</param>
        /// <returns>Builder with the <see cref="DocumentOwner"/> set.</returns>
        public PaperDocumentAssociationModelBuilder WithDocumentOwner(DocumentOwner documentOwner)
        {
            _documentOwner = documentOwner;
            return this;
        }

        /// <summary>
        /// Construct a <see cref="ChangeProposalDocumentAssociationModel"/> from the set values.
        /// </summary>
        /// <returns>The constructed model.</returns>
        public PaperDocumentAssociationModel Build()
        {
            var paperModel = new PaperDocumentAssociationModel
            {
                Classification = Classification,
                Releasability = Releasability,
                Author = Author,
                Meeting = Meeting,
                Title = Title,
                UploadedFile = File,
                PaperDocumentType = _paperDocumentType,
                SelectedSequenceNumber = AutoGenerateNumber ? null : SequenceNumber,
                DocumentOwner = _documentOwner
            };

            return paperModel;
        }
    }
}
