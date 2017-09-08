using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public class DocumentNumberGeneratorFactory
    {
        private readonly UnitOfWork _unitOfWork;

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
                generator = new PaperNumberGenerator(_unitOfWork);
            }
            else if (document is ChangeProposal)
            {
                generator = new ChangeProposalNumberGenerator(_unitOfWork);
            }
            // TODO: Implement remaining document types
            else
            {
                throw new NotImplementedException($"{typeof(Document)} type {typeof(T)} not implemented.");
            }

            return generator;
        }
    }
}
