using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Domain.Services.DocumentService.NumberGeneration;

namespace Nato.Cms.Domain.Services.DocConversionService
{
    /// <summary>
    /// Service responsible for converting a document from one type into another.
    /// </summary>
    public class DocumentConversionService
    {
        /// <summary>
        /// Unit of work used for database interaction.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentConversionService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work used for database interaction.</param>
        public DocumentConversionService(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Convert a Single Document <see cref="ChangeProposal"/> to a new Multi Document <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="changeProposal">Change Proposal to convert to a new Multi Document.</param>
        public void ConvertSingleChangeProposalToNewMultiGroup(ChangeProposal changeProposal)
        {
            if (changeProposal == null)
            {
                throw new ArgumentNullException(nameof(changeProposal), "Change Proposal cannot be null.");
            }

            var generator = SetupNumberGenerator(changeProposal);

            var nextDocumentGroupNumber = generator.GetNextMultiLinkNumber();
            var newMlGroup = new MultiDocumentGroup(changeProposal.GetLatestPublishedRevision().Meeting.Group, nextDocumentGroupNumber);
            _unitOfWork.GetRepository<MultiDocumentGroup>().Save(newMlGroup);

            ConvertSingleChangeProposalToExistingMultiGroup(changeProposal, newMlGroup);
        }

        /// <summary>
        /// Convert a Single Document <see cref="ChangeProposal"/> to an existing Multi Document <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="changeProposal">Change proposal to add to existing Multi Document.</param>
        /// <param name="multiDocumentGroup">Existing Multi Document to add Change Proposal to.</param>
        public void ConvertSingleChangeProposalToExistingMultiGroup(ChangeProposal changeProposal, MultiDocumentGroup multiDocumentGroup)
        {
            if (changeProposal == null)
            {
                throw new ArgumentNullException(nameof(changeProposal), "Change Proposal cannot be null.");
            }

            if (multiDocumentGroup == null)
            {
                throw new ArgumentNullException(nameof(multiDocumentGroup), "Multi Document Group cannot be null.");
            }

            var generator = SetupNumberGenerator(changeProposal);
            generator.SetMultiDocumentGroup(multiDocumentGroup);

            var newChangeProposalDocumentNumber = generator.GetNumber();
            changeProposal.ConvertToMultiLinkDocument(multiDocumentGroup, newChangeProposalDocumentNumber);
            _unitOfWork.GetRepository<ChangeProposal>().Save(changeProposal);
        }

        /// <summary>
        /// Setup a <see cref="ChangeProposalNumberGenerator"/> for creating a number for a Multi Document Change Proposal.
        /// </summary>
        /// <param name="changeProposal">Change proposal to create number generator for.</param>
        /// <returns>Number generator for a Multi Document Change Proposal.</returns>
        private ChangeProposalNumberGenerator SetupNumberGenerator(ChangeProposal changeProposal)
        {
            var generator = new ChangeProposalNumberGenerator(_unitOfWork);
            generator.SetChangeProposalType(ChangeProposalType.MultiLink);
            generator.SetConfigurationItem(changeProposal.ConfigurationItem);
            generator.SetMeeting(changeProposal.GetOriginalPublishedRevision().Meeting);
            generator.SetOriginator(changeProposal.Originator);
            generator.SetSequenceNumber(changeProposal.SequenceNumber);
            return generator;
        }
    }
}