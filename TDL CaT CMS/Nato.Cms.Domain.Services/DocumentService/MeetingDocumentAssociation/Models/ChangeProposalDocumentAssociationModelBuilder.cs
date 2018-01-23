using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.Domain.Services.DocumentService.MeetingDocumentAssociation.Models
{
    /// <summary>
    /// Builder for a <see cref="ChangeProposalDocumentAssociationModel"/>.
    /// </summary>
    public class ChangeProposalDocumentAssociationModelBuilder : BaseDocumentAssociationModelBuilder<ChangeProposalDocumentAssociationModelBuilder>
    {
        /// <summary>
        /// The <see cref="ConfigurationItem"/> for the document.
        /// </summary>
        private ConfigurationItem _configurationItem;

        /// <summary>
        /// The <see cref="MultiDocumentGroup"/> for the document.
        /// </summary>
        private MultiDocumentGroup _multiDocumentGroup;

        /// <summary>
        /// The <see cref="ConfigurationItemEdition"/> for the document.
        /// </summary>
        private ConfigurationItemEdition _targetEdition;

        /// <summary>
        /// The date for the Nato Effective Date.
        /// </summary>
        private DateTime? _ned;

        /// <summary>
        /// Whether Coordinated Implementation is required.
        /// </summary>
        private bool _cir;

        /// <summary>
        /// Type of the <see cref="ChangeProposal"/>.
        /// </summary>
        private ChangeProposalType _type;

        /// <summary>
        /// The <see cref="DocumentOwner"/> for the document.
        /// </summary>
        private DocumentOwner _documentOwner;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalDocumentAssociationModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for interaction with the database.</param>
        public ChangeProposalDocumentAssociationModelBuilder(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Associates the Id of the <see cref="ConfigurationItem"/>.
        /// </summary>
        /// <param name="configurationItemId">Id of the <see cref="ConfigurationItem"/>.</param>
        /// <returns>Builder with the <see cref="ConfigurationItem"/> set.</returns>
        public ChangeProposalDocumentAssociationModelBuilder WithConfigurationItemId(int configurationItemId)
        {
            _configurationItem = UnitOfWork.GetRepository<ConfigurationItem>().Get(configurationItemId);
            return this;
        }

        /// <summary>
        /// Associates the Id of the <see cref="MultiDocumentGroup"/>.
        /// </summary>
        /// <param name="multiLinkId">The Id of the <see cref="MultiDocumentGroup"/>.</param>
        /// <returns>Builder with the <see cref="MultiDocumentGroup"/> set.</returns>
        public ChangeProposalDocumentAssociationModelBuilder WithMultiLinkId(int? multiLinkId)
        {
            _multiDocumentGroup = multiLinkId.HasValue
                ? UnitOfWork.GetRepository<MultiDocumentGroup>().Get(multiLinkId.Value)
                : null;
            return this;
        }

        /// <summary>
        /// Associates the <see cref="ConfigurationItemEdition"/>.
        /// </summary>
        /// <param name="editionId">The Id of the <see cref="ConfigurationItemEdition"/>.</param>
        /// <returns>Builder with the <see cref="MultiDocumentGroup"/> set.</returns>
        public ChangeProposalDocumentAssociationModelBuilder WithTargetEditionId(int? editionId)
        {
            _targetEdition = editionId.HasValue
                ? UnitOfWork.GetRepository<ConfigurationItemEdition>().Get(editionId.Value)
                : null;
            return this;
        }

        /// <summary>
        /// Associates the Coordinated Implementation Required flag.
        /// </summary>
        /// <param name="cir">Value as to whether Coordinated Implementation is required.</param>
        /// <returns>Builder with the Coordinated Implemention Required flag set.</returns>
        public ChangeProposalDocumentAssociationModelBuilder WithCoordinatedImplementation(bool cir)
        {
            _cir = cir;
            return this;
        }

        /// <summary>
        /// Associates the Nato Effective Date.
        /// </summary>
        /// <param name="ned">Nato Effective Date to associate.</param>
        /// <returns>Builder with the Nato Effective Date flag set.</returns>
        public ChangeProposalDocumentAssociationModelBuilder WithNed(DateTime? ned)
        {
            _ned = ned;
            return this;
        }

        /// <summary>
        /// Associates the Change Proposal Type.
        /// </summary>
        /// <param name="type">Type of Change Proposal to associate.</param>
        /// <returns>Builder with the <see cref="ChangeProposalType"/> set.</returns>
        public ChangeProposalDocumentAssociationModelBuilder WithChangeProposalType(ChangeProposalType type)
        {
            _type = type;
            return this;
        }

        /// <summary>
        /// Sets the <see cref="DocumentOwner"/>.
        /// </summary>
        /// <param name="documentOwner">The <see cref="DocumentOwner"/>.</param>
        /// <returns>Builder with the <see cref="DocumentOwner"/> set.</returns>
        public ChangeProposalDocumentAssociationModelBuilder WithDocumentOwner(DocumentOwner documentOwner)
        {
            _documentOwner = documentOwner;
            return this;
        }

        /// <summary>
        /// Construct a <see cref="ChangeProposalDocumentAssociationModel"/> from the set values.
        /// </summary>
        /// <returns>The constructed model.</returns>
        public ChangeProposalDocumentAssociationModel Build()
        {
            var changeProposalModel = new ChangeProposalDocumentAssociationModel
            {
                Classification = Classification,
                Releasability = Releasability,
                Meeting = Meeting,
                Author = Author,
                Title = Title,
                ConfigurationItem = _configurationItem,
                CoordinatedImplementation = _cir,
                Ned = _ned,
                MultiDocumentGroup = _multiDocumentGroup,
                ChangeProposalType = _type,
                TargetEdition = _targetEdition,
                UploadedFile = File,
                SelectedSequenceNumber = AutoGenerateNumber ? null : SequenceNumber,
                DocumentOwner = _documentOwner
            };

            return changeProposalModel;
        }
    }
}
