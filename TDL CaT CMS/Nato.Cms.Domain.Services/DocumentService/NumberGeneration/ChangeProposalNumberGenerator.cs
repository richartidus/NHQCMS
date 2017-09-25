using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Generates change proposal numbers
    /// </summary>
    public class ChangeProposalNumberGenerator : CapabilityTeamDocumentNumberGenerator
    {
        /// <summary>
        /// Type of change proposal
        /// </summary>
        private ChangeProposalType _changeProposalType;

        /// <summary>
        /// Configuration item change proposal is for
        /// </summary>
        private ConfigurationItem _configurationItem;

        /// <summary>
        /// Multi Document group.
        /// </summary>
        private MultiDocumentGroup _multiDocumentGroup;

        /// <summary>
        /// The sequence number, to be used if a value is assigned.
        /// </summary>
        private int? _sequenceNumber;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalNumberGenerator"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public ChangeProposalNumberGenerator(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Set the type of change proposal to generate number for
        /// </summary>
        /// <param name="changeProposalType">Change proposal type</param>
        /// <returns>This number generator</returns>
        public ChangeProposalNumberGenerator SetChangeProposalType(ChangeProposalType changeProposalType)
        {
            _changeProposalType = changeProposalType;

            return this;
        }

        /// <summary>
        /// Set the configuration item for the number generator
        /// </summary>
        /// <param name="configurationItem">Configuration Item</param>
        /// <returns>This number generator</returns>
        public ChangeProposalNumberGenerator SetConfigurationItem(ConfigurationItem configurationItem)
        {
            _configurationItem = configurationItem;

            return this;
        }

        /// <summary>
        /// Sets the sequence number to generate the number for.
        /// </summary>
        /// <param name="sequenceNumber">Sequence number to generate.</param>
        /// <returns>The number generator.</returns>
        public ChangeProposalNumberGenerator SetSequenceNumber(int? sequenceNumber)
        {
            _sequenceNumber = sequenceNumber;

            return this;
        }

        /// <summary>
        /// Set Multi Document group for the generator
        /// </summary>
        /// <param name="multiDocumentGroup">Multi Document group</param>
        /// <returns>This number generator</returns>
        public ChangeProposalNumberGenerator SetMultiDocumentGroup(MultiDocumentGroup multiDocumentGroup)
        {
            _multiDocumentGroup = multiDocumentGroup;

            return this;
        }

        /// <summary>
        /// Generates the number for a document.
        /// </summary>
        /// <returns>Generated number for the document.</returns>
        public override string GetNumber()
        {
            var documentRelevancy = GetDocumentRelevancyNumber();
            var nextChangeProposalNumber = _sequenceNumber.HasValue ? _sequenceNumber.Value : GetNextChangeProposalNumber();

            var documentNumber = string.Format(
                "{0}-{1}-{2:D3}-{3}-{4}-M{5:D2}",
                _configurationItem.Group.DocumentPrefix,
                documentRelevancy,
                nextChangeProposalNumber,
                _configurationItem.Abbreviation,
                Originator.Abbreviation,
                Meeting.Number);

            return documentNumber;
        }

        /// <summary>
        /// Gets the number for a specific revision of a document.
        /// </summary>
        /// <returns>Generated number for a revision of a document.</returns>
        public override string GetDocumentNumberForRevision()
        {
            return $"{GetNumber()}-R{_revisionNumber}";
        }

        /// <summary>
        /// Generates a templated Change Proposal number, leaving a placeholder for the sequence number.
        /// </summary>
        /// <returns>Change Proposal number, with a placeholder for the sequence number.</returns>
        public string GetTemplatedNumber()
        {
            var documentRelevancy = GetDocumentRelevancyNumber();

            var documentNumber = string.Format(
                "{0}-{1}-%s-{2}-{3}-M{4:D2}",
                _configurationItem.Group.DocumentPrefix,
                documentRelevancy,
                _configurationItem.Abbreviation,
                Originator.Abbreviation,
                Meeting.Number);

            return documentNumber;
        }

        /// <summary>
        /// Gets the next <see cref="ChangeProposalType.MultiLink"/> document number.
        /// </summary>
        /// <returns>The next <see cref="ChangeProposalType.MultiLink"/> document number.</returns>
        public int GetNextMultiLinkNumber()
        {
            var nextMultiLinkNumber = 1;

            var highestMultiDocument = GetRepository<MultiDocumentGroup>()
                .Get(documentGroup => documentGroup.Group.Id == Meeting.Group.Id)
                .OrderByDescending(documentGroup => documentGroup.Number)
                .FirstOrDefault();

            if (highestMultiDocument != null)
            {
                nextMultiLinkNumber = highestMultiDocument.Number + 1;
            }

            return nextMultiLinkNumber;
        }

        /// <summary>
        /// Gets the next <see cref="ChangeProposalType.SingleLink"/> document number.
        /// </summary>
        /// <returns>The next <see cref="ChangeProposalType.SingleLink"/> document number.</returns>
        public int GetNextChangeProposalNumber()
        {
            var nextChangeProposalNumber = 1;

            var highestChangeProposal = GetHighestChangeProposal();
            if (highestChangeProposal != null)
            {
                nextChangeProposalNumber = highestChangeProposal.SequenceNumber.Value + 1;
            }

            return nextChangeProposalNumber;
        }

        /// <summary>
        /// Gets the <see cref="ChangeProposal"/> with the highest <see cref="Document.SequenceNumber"/>.
        /// </summary>
        /// <returns>The <see cref="ChangeProposal"/> with the highest <see cref="Document.SequenceNumber"/>.</returns>
        private ChangeProposal GetHighestChangeProposal()
        {
            var highestChangeProposal = GetRepository<ChangeProposal>()
                .Get(
                    changeProposal =>
                        changeProposal.ConfigurationItem.Id == _configurationItem.Id &&
                        changeProposal.Group.Id == Meeting.Group.Id)
                .OrderByDescending(changeProposal => changeProposal.SequenceNumber)
                .FirstOrDefault();

            return highestChangeProposal;
        }

        /// <summary>
        /// Get the document relevancy number.
        /// </summary>
        /// <returns>The next document relevancy number.</returns>
        private string GetDocumentRelevancyNumber()
        {
            var documentRelevancyNumber = default(string);

            switch (_changeProposalType)
            {
                case ChangeProposalType.SingleLink:
                    documentRelevancyNumber = "SD";
                    break;
                case ChangeProposalType.MultiLink:
                    var multiLinkNumber = 1;
                    if (_multiDocumentGroup != null)
                    {
                        multiLinkNumber = _multiDocumentGroup.Number;
                    }
                    else
                    {
                        multiLinkNumber = GetNextMultiLinkNumber();
                    }

                    documentRelevancyNumber = string.Format("MD{0:D3}", multiLinkNumber);
                    break;
            }

            return documentRelevancyNumber;
        }
    }
}
