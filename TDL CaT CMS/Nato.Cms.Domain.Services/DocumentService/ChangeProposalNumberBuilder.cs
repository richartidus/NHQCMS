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
            (ChangeProposalType type, ConfigurationItem configurationItem, DocumentOwner originator, Meeting meeting,MultiDocumentGroup existingMultiDocumentGroup= default (MultiDocumentGroup))
        {
            var documentRelevancy = GetDocumentRelevancyNumber(type, existingMultiDocumentGroup,meeting);
            var nextChangeProposalNumber = GetNextChangeProposalNumber(configurationItem,meeting);

            var documentNumber = string.Format("{0}-{1}-{2:D3}-{3}-{4}-M{5:D2}",
                configurationItem.Group.DocumentPrefix,
                documentRelevancy,
                nextChangeProposalNumber,
                configurationItem.Abbreviation,
                originator.Abbreviation,
                meeting.Number);

            return documentNumber;
        }

        private string GetDocumentRelevancyNumber(ChangeProposalType type, MultiDocumentGroup existingMultiDocumentGroup,Meeting meeting)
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
                    else
                    {
                        multiLinkNumber = GetNextMultiLinkNumber(meeting.Group);
                    }
                    documentRelevancyNumber = string.Format("MD{0:D3}", multiLinkNumber);
                    break;
            }

            return documentRelevancyNumber;
        }

        public int GetNextMultiLinkNumber(Group group)
        {
            var highestNumber  = m_unitOfWork.GetRepository<MultiDocumentGroup>().Get(documentGroup=> documentGroup.Group.Id == group.Id).Max(m => m.Number);
            return highestNumber + 1;

        }

        public int GetNextChangeProposalNumber(ConfigurationItem configurationItem, Meeting meeting)
        {
            var nextChangeProposalNumber = 1;

            var highestChangeProposal = GetHighestChangeProposal(configurationItem,meeting);
            if (highestChangeProposal != null)
            {
                nextChangeProposalNumber = highestChangeProposal.Number + 1;
            }

            return nextChangeProposalNumber;
        }

        private ChangeProposal GetHighestChangeProposal(ConfigurationItem configurationItem, Meeting meeting)
        {
            var highestChangeProposal = m_unitOfWork.GetRepository<ChangeProposal>()
                .Get(changeProposal => changeProposal.ConfigurationItem.Id == configurationItem.Id && changeProposal.Revisions.FirstOrDefault().Meeting.Group.Id==meeting.Group.Id )
                .OrderByDescending(changeProposal => changeProposal.Number)
                .FirstOrDefault();

            return highestChangeProposal;
        }
    }
}
