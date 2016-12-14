using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for generic repositories for document types
    /// </summary>
    public static class DocumentTypeRepository
    {
        /// <summary>
        /// Name of the presentation document type in the database.
        /// </summary>
        public const string Presentation = "Presentation";

        /// <summary>
        /// Name of the working paper document type in the database.
        /// </summary>
        public const string WorkingPaper = "Working Paper";

        /// <summary>
        /// Name of the information paper document type in the database.
        /// </summary>
        public const string InformationPaper = "Information Paper";

        /// <summary>
        /// Name of the document document type in the database.
        /// </summary>
        public const string GeneralDocument = "General Document";

        /// <summary>
        /// Name of the change proposal document type in the database.
        /// </summary>
        public const string ChangeProposal = "Change Proposal";

        /// <summary>
        /// Name of the AC/322 document type in the database.
        /// </summary>
        public const string CommentSheet = "Comment Sheet";

        /// <summary>
        /// Name of the AC/322 document type in the database.
        /// </summary>
        public const string Ac322Document = "AC/322";

        /// <summary>
        /// Name of the Action Sheet document type in the database.
        /// </summary>
        public const string ActionSheet = "Action Sheet";

        /// <summary>
        /// Name of the IMSTAM document type in the database.
        /// </summary>
        public const string ImstamDocument = "IMSTAM";

        /// <summary>
        /// Name of the NHQC3S document type in the database.
        /// </summary>
        public const string Nhqc3sDocument = "NHQC3S";

        /// <summary>
        /// Name of the IMSWM document type in the database.
        /// </summary>
        public const string ImswmDocument = "IMSWM";

        /// <summary>
        /// Name of the IMSM document type in the database.
        /// </summary>
        public const string ImsmDocument = "IMSM";

        /// <summary>
        /// Name of the MCM document type in the database.
        /// </summary>
        public const string McmDocument = "MCM";

        /// <summary>
        /// Returns the document type for information paper documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static PaperDocumentType GetInformationPaperType(this GenericRepository<PaperDocumentType> repository)
        {
            return GetDocumentType(repository, InformationPaper);
        }

        /// <summary>
        /// Returns the document type for working paper documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static PaperDocumentType GetWorkingPaperType(this GenericRepository<PaperDocumentType> repository)
        {
            return GetDocumentType(repository, WorkingPaper);
        }

        /// <summary>
        /// Returns the document type for general documents.
        /// </summary>
        /// <param name="repository">Repository this extension method will extend.</param>
        /// <returns>The document type.</returns>
        public static GeneralDocumentType GetGeneralDocumentType(this GenericRepository<GeneralDocumentType> repository)
        {
            return repository.Get(type => type.Name == GeneralDocument).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for presentation documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static PaperDocumentType GetPresentationType(this GenericRepository<PaperDocumentType> repository)
        {
            return GetDocumentType(repository, Presentation);
        }

        /// <summary>
        /// Returns the document type for comment sheet documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static CapabilityTeamDocumentType GetCommentSheetType(
            this GenericRepository<CapabilityTeamDocumentType> repository)
        {
            return repository.Get(type => type.Name == CommentSheet).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for document
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        private static PaperDocumentType GetDocumentType(
            GenericRepository<PaperDocumentType> repository,
            string documentTypeName)
        {
            return repository.Get(type => type.Name == documentTypeName).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for change proposal documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static CapabilityTeamDocumentType GetChangeProposalType(
            this GenericRepository<CapabilityTeamDocumentType> repository)
        {
            return repository.Get(type => type.Name == ChangeProposal).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for AC322 documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetAc322DocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == Ac322Document).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for IMSTAM documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetImstamDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == ImstamDocument).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for IMSWM documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetImswmDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == ImswmDocument).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for NHQC3S documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetNhqc3sDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == Nhqc3sDocument).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for IMSM documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetImsmDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == ImsmDocument).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for MCM documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetMcmDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == McmDocument).FirstOrDefault();
        }
    }
}
