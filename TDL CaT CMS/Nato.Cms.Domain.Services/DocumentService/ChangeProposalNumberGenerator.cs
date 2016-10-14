using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Generates change proposal numbers
    /// </summary>
    public class ChangeProposalNumberGenerator : CapabilityTeamDocumentNumberGenerator
    {
        /// <summary>
        /// Type of change proposal
        /// </summary>
        private ChangeProposalType m_changeProposalTypetype;

        /// <summary>
        /// Configuration item change proposal is for
        /// </summary>
        private ConfigurationItem m_configurationItem;

        /// <summary>
        /// Multi document group.
        /// </summary>
        private MultiDocumentGroup m_multiDocumentGroup;

        /// <summary>
        /// Generates change proposal numbers
        /// </summary>
        /// <param name="unitOfWork"></param>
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
            m_changeProposalTypetype = changeProposalType;

            return this;
        }

        /// <summary>
        /// Set the configuration item for the number generator
        /// </summary>
        /// <param name="configurationItem">Configuration Item</param>
        /// <returns>This number generator</returns>
        public ChangeProposalNumberGenerator SetConfigurationItem(ConfigurationItem configurationItem)
        {
            m_configurationItem = configurationItem;

            return this;
        }

        /// <summary>
        /// Set Multi document group for the generator
        /// </summary>
        /// <param name="multiDocumentGroup">Multi document group</param>
        /// <returns>This number generator</returns>
        public ChangeProposalNumberGenerator SetMultiDocumentGroup(MultiDocumentGroup multiDocumentGroup)
        {
            m_multiDocumentGroup = multiDocumentGroup;

            return this;
        }

        /// <summary>
        /// Generates Change Proposal numbers
        /// </summary>
        /// <returns>Change Proposal number</returns>
        public override string GetNumber()
        {
            var documentRelevancy = GetDocumentRelevancyNumber();
            var nextChangeProposalNumber = GetNextChangeProposalNumber();

            var documentNumber = string.Format(
                "{0}-{1}-{2:D3}-{3}-{4}-M{5:D2}",
                m_configurationItem.Group.DocumentPrefix,
                documentRelevancy,
                nextChangeProposalNumber,
                m_configurationItem.Abbreviation,
                Originator.Abbreviation,
                Meeting.Number);

            return documentNumber;
        }

        private string GetDocumentRelevancyNumber()
        {
            var documentRelevancyNumber = default(string);

            switch (m_changeProposalTypetype)
            {
                case ChangeProposalType.SingleLink:
                    documentRelevancyNumber = "SD";
                    break;
                case ChangeProposalType.MultiLink:
                    var multiLinkNumber = 1;
                    if (m_multiDocumentGroup != null)
                    {
                        multiLinkNumber = m_multiDocumentGroup.Number;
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

        public int GetNextChangeProposalNumber()
        {
            var nextChangeProposalNumber = 1;

            var highestChangeProposal = GetHighestChangeProposal();
            if (highestChangeProposal != null)
            {
                nextChangeProposalNumber = highestChangeProposal.Number + 1;
            }

            return nextChangeProposalNumber;
        }

        private ChangeProposal GetHighestChangeProposal()
        {
            var highestChangeProposal = GetRepository<ChangeProposal>()
                .Get(
                    changeProposal =>
                        changeProposal.ConfigurationItem.Id == m_configurationItem.Id &&
                        changeProposal.Revisions.FirstOrDefault().Meeting.Group.Id == Meeting.Group.Id)
                .OrderByDescending(changeProposal => changeProposal.Number)
                .FirstOrDefault();

            return highestChangeProposal;
        }
    }
}
