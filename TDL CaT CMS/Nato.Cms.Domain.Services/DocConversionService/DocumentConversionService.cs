using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        /// Convert a single link <see cref="ChangeProposal"/> to a multi link <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="multiGroupType">Indicates whether to create a new <see cref="MultiDocumentGroup"/> or to attach the
        /// Change Proposal to an existing one.</param>
        /// <param name="changeProposal">Change Proposal to convert to a multi link document.</param>
        public void ConvertSingleChangeProposalToMultiGroup(ChangeProposalExistingMultiLink multiGroupType, ChangeProposal changeProposal)
        {
            if (changeProposal == null)
            {
                throw new ArgumentNullException($"{nameof(changeProposal)}", "Change Proposal cannot be null.");
            }

            if (multiGroupType == ChangeProposalExistingMultiLink.New)
            {
                var generator = new ChangeProposalNumberGenerator(_unitOfWork);
                generator.SetChangeProposalType(ChangeProposalType.MultiLink);
                generator.SetConfigurationItem(changeProposal.ConfigurationItem);
                generator.SetMeeting(changeProposal.GetLatestRevision().Meeting);
                generator.SetOriginator(changeProposal.Originator);

                var nextDocumentGroupNumber = generator.GetNextMultiLinkNumber();
                var newMlGroup = new MultiDocumentGroup(
                    changeProposal.GetLatestRevision().Meeting.Group,
                    nextDocumentGroupNumber);

                _unitOfWork.GetRepository<MultiDocumentGroup>().Save(newMlGroup);

                var newChangeProposalDocumentNumber = generator.GetNumber();
                changeProposal.ConvertToMultiLinkDocument(newMlGroup, newChangeProposalDocumentNumber);
                _unitOfWork.GetRepository<ChangeProposal>().Save(changeProposal);
            }
        }
    }
}