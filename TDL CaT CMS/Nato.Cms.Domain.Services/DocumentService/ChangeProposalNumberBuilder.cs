using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public class ChangeProposalNumberBuilder
    {
        private readonly UnitOfWork m_unitOfWork;

        public ChangeProposalNumberBuilder(UnitOfWork unitOfWork)
        {
            m_unitOfWork = unitOfWork;
        }

        public string GetChangeProposalDocumentNumber
            (ChangeProposalType type, ConfigurationItem configurationItem, DocumentOwner originator, Meeting meeting, int revision, MultiDocumentGroup existingMultiDocumentGroup= default (MultiDocumentGroup))
        {
            var documentRelevancy = GetDocumentRelevancyNumber(type, existingMultiDocumentGroup);
            var nextChangeProposalNumber = GetNextChangeProposalNumber(configurationItem);

            var documentNumber = string.Format("{0}-{1}-{2:D3}-{3}-{4}-M{5:D2}-R{6}",
                configurationItem.Group.DocumentPrefix,
                documentRelevancy,
                nextChangeProposalNumber,
                configurationItem.Abbreviation,
                originator.Abbreviation,
                meeting.Number,
                revision);

            return documentNumber;
        }

        private string GetDocumentRelevancyNumber(ChangeProposalType type, MultiDocumentGroup existingMultiDocumentGroup)
        {
            var documentRelevancyNumber = default(string);

            switch (type)
            {
                case ChangeProposalType.SingleLink:
                    documentRelevancyNumber = "SD";
                    break;
                case ChangeProposalType.MultiLink:
                    var multiLinkNumber = 1;
                    if (existingMultiDocumentGroup != null)
                    {
                        multiLinkNumber = existingMultiDocumentGroup.Number;
                    }
                    documentRelevancyNumber = string.Format("MD{0:D3}", multiLinkNumber);
                    break;
            }

            return documentRelevancyNumber;
        }

        private int GetNextChangeProposalNumber(ConfigurationItem configurationItem)
        {
            var nextChangeProposalNumber = 1;

            var highestChangeProposal = GetHighestChangeProposal(configurationItem);
            if (highestChangeProposal != null)
            {
                nextChangeProposalNumber = highestChangeProposal.Number + 1;
            }

            return nextChangeProposalNumber;
        }

        private ChangeProposal GetHighestChangeProposal(ConfigurationItem configurationItem)
        {
            var highestChangeProposal = m_unitOfWork.GetRepository<ChangeProposal>()
                .Get(changeProposal => changeProposal.ConfigurationItem.Id == configurationItem.Id)
                .OrderByDescending(changeProposal => changeProposal.Number)
                .FirstOrDefault();

            return highestChangeProposal;
        }
    }
}
