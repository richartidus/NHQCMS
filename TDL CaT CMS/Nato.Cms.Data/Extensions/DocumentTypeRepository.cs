using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for generic repositories for document types
    /// </summary>
    public static class DocumentTypeRepository
    {
        /// <summary>
        /// Name of the working paper document type in the database
        /// </summary>
        private const string WORKING_PAPER = "Working Paper";

        /// <summary>
        /// Name of the information paper document type in the database
        /// </summary>
        private const string INFORMATION_PAPER = "Information Paper";

        /// <summary>
        /// Name of the document document type in the database
        /// </summary>
        private const string DOCUMENT = "Document";

        /// <summary>
        /// Name of the note document type in the database
        /// </summary>
        private const string NOTE = "Note";

        /// <summary>
        /// Name of the presentation document type in the database
        /// </summary>
        private const string PRESENTATION = "Presentation";

        /// <summary>
        /// Name of the change proposal document type in the database
        /// </summary>
        private const string CHANGE_PROPOSAL = "Change Proposal";

        /// <summary>
        /// Name of the AC/322 document type in the database
        /// </summary>
        private const string COMMENT_SHEET = "Comment Sheet";

        /// <summary>
        /// Name of the AC/322 document type in the database
        /// </summary>
        private const string AC322_DOCUMENT = "AC/322";

        /// <summary>
        /// Name of the IMSTAM document type in the database
        /// </summary>
        private const string IMSTAM_DOCUMENT = "IMSTAM";

        /// <summary>
        /// Name of the NHQC3S document type in the database
        /// </summary>
        private const string NHQC3S_DOCUMENT = "NHQC3S";

        /// <summary>
        /// Name of the IMSWM document type in the database
        /// </summary>
        private const string IMSWM_DOCUMENT = "IMSWM";

        /// <summary>
        /// Name of the IMSM document type in the database
        /// </summary>
        private const string IMSM_DOCUMENT = "IMSM";

        /// <summary>
        /// Name of the MCM document type in the database
        /// </summary>
        private const string MCM_DOCUMENT = "MCM";

        

        /// <summary>
        /// Name of the IMSM document type in the database
        /// </summary>
        private const string IMSM_DOCUMENT = "IMSM";

        /// <summary>
        /// Name of the MCM document type in the database
        /// </summary>
        private const string MCM_DOCUMENT = "MCM";

        /// <summary>
        /// Returns the document type for information paper documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static PaperDocumentType GetInformationPaperType(this GenericRepository<PaperDocumentType> repository)
        {
            return GetDocumentType(repository, INFORMATION_PAPER);
        }

        /// <summary>
        /// Returns the document type for working paper documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static PaperDocumentType GetWorkingPaperType(this GenericRepository<PaperDocumentType> repository)
        {
            return GetDocumentType(repository, WORKING_PAPER);
        }

        /// <summary>
        /// Returns the document type for comment sheet documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static CapabilityTeamDocumentType GetCommentSheetType(this GenericRepository<CapabilityTeamDocumentType> repository)
        {
            return repository.Get(type => type.Name == COMMENT_SHEET).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for document
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        private static PaperDocumentType GetDocumentType(GenericRepository<PaperDocumentType> repository, string documentTypeName)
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
            return repository.Get(type => type.Name == CHANGE_PROPOSAL).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for AC322 documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetAc322DocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == AC322_DOCUMENT).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for IMSTAM documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetImstamDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == IMSTAM_DOCUMENT).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for IMSWM documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetImswmDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == IMSWM_DOCUMENT).FirstOrDefault();
        }
        
        /// <summary>
        /// Returns the document type for NHQC3S documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetNhqc3sDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == NHQC3S_DOCUMENT).FirstOrDefault();
        }


        /// <summary>
        /// Returns the document type for IMSM documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetImsmDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == IMSM_DOCUMENT).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for MCM documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetMcmDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == MCM_DOCUMENT).FirstOrDefault();
        }


        /// <summary>
        /// Returns the document type for IMSM documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetImsmDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == IMSM_DOCUMENT).FirstOrDefault();
        }

        /// <summary>
        /// Returns the document type for MCM documents
        /// </summary>
        /// <param name="repository">Repository this extension method will extend</param>
        /// <returns>The document type</returns>
        public static ImsDocumentType GetMcmDocumentType(
            this GenericRepository<ImsDocumentType> repository)
        {
            return repository.Get(type => type.Name == MCM_DOCUMENT).FirstOrDefault();
        }

    }
}
