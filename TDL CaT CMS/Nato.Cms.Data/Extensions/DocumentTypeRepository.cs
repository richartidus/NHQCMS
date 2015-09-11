using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for generic repositories for document types
    /// </summary>
    public static class DocumentTypeRepository
    {

        private const string WORKING_PAPER = "Working Paper";
        private const string INFORMATION_PAPER = "Information Paper";
        private const string DOCUMENT = "Document";
        private const string NOTE ="Note";
        private const string PRESENTATION ="Presentation";
        private const string CHANGE_PROPOSAL="Change Proposal";
        private const string COMMENT_SHEET = "Comment Sheet";

        public static PaperDocumentType GetInformationPaperType(this GenericRepository<PaperDocumentType> repository)
        {
            return GetDocumentType(repository, INFORMATION_PAPER);
        }

        public static PaperDocumentType GetWorkingPaperType(this GenericRepository<PaperDocumentType> repository)
        {
            return GetDocumentType(repository, WORKING_PAPER);
        }

        public static CapabilityTeamDocumentType GetCommentSheetType(this GenericRepository<CapabilityTeamDocumentType> repository)
        {
            return repository.Get(type => type.Name == COMMENT_SHEET).FirstOrDefault();
        }

        private static PaperDocumentType GetDocumentType(GenericRepository<PaperDocumentType> repository, string documentTypeName)
        {
            return repository.Get(type => type.Name == documentTypeName).FirstOrDefault();
        }

        public static CapabilityTeamDocumentType GetChangeProposalType(
            this GenericRepository<CapabilityTeamDocumentType> repository)
        {
            return repository.Get(type => type.Name == CHANGE_PROPOSAL).FirstOrDefault();
        }

    }
}
