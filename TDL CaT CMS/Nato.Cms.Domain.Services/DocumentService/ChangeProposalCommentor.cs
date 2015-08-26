using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public class ChangeProposalCommentor
    {
        private ChangeProposal m_changeProposal;
        private UnitOfWork m_unitOfWork;

        public ChangeProposalCommentor(ChangeProposal changeProposal, UnitOfWork unitOfWork)
        {
            m_changeProposal = changeProposal;
            m_unitOfWork = unitOfWork;
        }

        public Revision NewCommentSheet(DocumentOwner originator, Meeting meeting, Classification classification, Releasability releasability)
        {
            var commentSheet = m_changeProposal.GetLatestCommentSheet(originator, meeting);
            if (commentSheet == null)
            {
                var commentSheetType = m_unitOfWork.GetRepository<CapabilityTeamDocumentType>().Get(documentType => documentType.Name == "Comment Sheet").First();
                commentSheet = new CommentSheet(m_changeProposal.DocumentNumber, originator, commentSheetType)
                {
                    Title = m_changeProposal.Title
                };
                m_changeProposal.CommentSheets.Add(commentSheet);
            }

            var revision = commentSheet.NewRevision(meeting, classification, releasability);

            m_unitOfWork.GetRepository<ChangeProposal>().Save(m_changeProposal);

            return revision;
        }
    }
}
