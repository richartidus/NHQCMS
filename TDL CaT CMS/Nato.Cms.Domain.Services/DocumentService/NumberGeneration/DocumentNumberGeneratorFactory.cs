using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Enums;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Factory to get the current <see cref="IDocumentNumberGenerator"/> for a <see cref="Document"/>.
    /// </summary>
    public class DocumentNumberGeneratorFactory
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentNumberGeneratorFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public DocumentNumberGeneratorFactory(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // TODO: Add overload for new documents (where a document object doesn't exist).
        public IDocumentNumberGenerator GetGenerator<T>(T document, Meeting meeting) where T : Document
        {
            var generator = default(IDocumentNumberGenerator);

            if (document is Paper)
            {
                var paperDocument = document as Paper;
                generator = new PaperNumberGenerator(_unitOfWork)
                    .SetPaperType(GetPaperDocumentNumberType(paperDocument))
                    .SetSequenceNumber(document.SequenceNumber)
                    .SetOriginator(document.Originator)
                    .SetMeeting(meeting)
                    .SetRevisionNumber<PaperNumberGenerator>(document.RevisionNumber)
                    .SetTitle(document.Title);
            }
            else if (document is ChangeProposal)
            {
                var changeProposalDocument = document as ChangeProposal;
                generator = new ChangeProposalNumberGenerator(_unitOfWork)
                    .SetChangeProposalType(ChangeProposalType.SingleLink)
                    .SetSequenceNumber(changeProposalDocument.Number)
                    .SetConfigurationItem(changeProposalDocument.ConfigurationItem)
                    .SetMeeting(meeting)
                    .SetOriginator(changeProposalDocument.Originator)
                    .SetRevisionNumber<ChangeProposalNumberGenerator>(document.RevisionNumber);
            }
            else if (document is CommentSheet)
            {
                var commentSheet = document as CommentSheet;
                generator = new CommentSheetNumberGenerator(_unitOfWork)
                    .SetMeeting(meeting)
                    .SetOriginator(commentSheet.Originator)
                    .SetRevisionNumber<CommentSheetNumberGenerator>(commentSheet.RevisionNumber)
                    .SetChangeProposal(commentSheet.ChangeProposal)
                    .SetChangeProposalGroupBase(commentSheet.ChangeProposalGroupBase);
            }
            // TODO: Implement remaining document types
            else
            {
                throw new NotImplementedException($"{typeof(Document)} type {typeof(T)} not implemented.");
            }

            return generator;
        }

        private PaperDocumentType GetPaperDocumentNumberType(Paper paper)
        {
            var paperType = default(PaperDocumentType);

            switch (paper.PaperType)
            {
                case PaperType.WorkingPaper:
                    paperType = _unitOfWork.GetRepository<PaperDocumentType>().GetWorkingPaperType();
                    break;
                case PaperType.InformationPaper:
                    paperType = _unitOfWork.GetRepository<PaperDocumentType>().GetInformationPaperType();
                    break;
                case PaperType.Presentation:
                    paperType = _unitOfWork.GetRepository<PaperDocumentType>().GetPresentationType();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(paper.PaperType), $"Paper type {paper.PaperType} not implemented.");
            }

            return paperType;
        }
    }
}
