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

        /// <summary>
        /// Gets a configured document number generator for the provided document.
        /// </summary>
        /// <typeparam name="T">Type of document to generate the number for.</typeparam>
        /// <param name="document">Document to get the configured generator for.</param>
        /// <param name="meeting">Meeting the document number will be generated against.</param>
        /// <returns>Configured document number generator.</returns>
        public IDocumentNumberGenerator GetGenerator<T>(T document, Meeting meeting)
            where T : Document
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
                    .SetChangeProposalType(changeProposalDocument.IsMultiDocumentChangeProposal ? ChangeProposalType.MultiLink : ChangeProposalType.SingleLink)
                    .SetSequenceNumber(changeProposalDocument.SequenceNumber)
                    .SetConfigurationItem(changeProposalDocument.ConfigurationItem)
                    .SetMeeting(meeting)
                    .SetOriginator(changeProposalDocument.Originator)
                    .SetRevisionNumber<ChangeProposalNumberGenerator>(document.RevisionNumber)
                    .SetMultiDocumentGroup(changeProposalDocument.ChangeProposalGroup as MultiDocumentGroup);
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
            else
            {
                throw new NotImplementedException($"{typeof(Document)} type {typeof(T)} not implemented.");
            }

            return generator;
        }

        /// <summary>
        /// Gets the <see cref="PaperDocumentType"/> for the passed paper.
        /// </summary>
        /// <param name="paper">Paper to get type of.</param>
        /// <returns>Type of paper.</returns>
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
