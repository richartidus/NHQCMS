using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Generates AC322 document numbers
    /// </summary>
    public class Ac322DocumentNumberGenerator : IDocumentNumberGenerator
    {
        /// <summary>
        /// Unit of work this class will use to retrieve data
        /// </summary>
        private UnitOfWork m_unitOfWork;

        /// <summary>
        /// Generates AC322 document numbers
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use in retrieving data</param>
        public Ac322DocumentNumberGenerator(UnitOfWork unitOfWork)
        {
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Group the document is being sent to
        /// </summary>
        public Group TargetSubStructure { get; set; }

        /// <summary>
        /// Document type
        /// </summary>
        public Ac322DocumentSubType DocumentType { get; set; }

        /// <summary>
        /// Caveat of the document
        /// </summary>
        public Community Caveat { get; set; }

        /// <summary>
        /// Year document was generated
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Generates the number for a document.
        /// </summary>
        /// <returns>Generated number for the document.</returns>
        public string GetNumber()
        {
            string documentNumber = string.Empty;
            string natoOwnedDocumentFormat = "AC/322({0}){1}({2}){3:D4}";
            string eapcOwnedDocumentFormat = "AC/322({0})(EAPC){1}({2}){3:D4}";

            if (TargetSubStructure.GroupType == GroupType.Board)
            {
                natoOwnedDocumentFormat = "AC/322-{1}({2}){3:D4}";
                eapcOwnedDocumentFormat = "AC/322-(EAPC){1}({2}){3:D4}";
            }

            if (IsOwnedByNato())
            {
                documentNumber = GenerateDocumentNumberForFormat(natoOwnedDocumentFormat);
            }
            else
            {
                documentNumber = GenerateDocumentNumberForFormat(eapcOwnedDocumentFormat);
            }

            return documentNumber;
        }

        /// <summary>
        /// Gets the number for a specific revision of a document.
        /// </summary>
        /// <returns>Generated number for a revision of a document.</returns>
        public string GetDocumentNumberForRevision()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns the document number using the provided format
        /// </summary>
        /// <param name="format"></param>
        /// <returns></returns>
        private string GenerateDocumentNumberForFormat(string format)
        {
            return string.Format(
                format,
                TargetSubStructure.DocumentPrefix,
                GetDocumentTypeAbbreviation(),
                Year,
                GetNextSequenceNumber());
        }

        /// <summary>
        /// Returns whether document is to be owned by NATO community
        /// </summary>
        /// <returns></returns>
        /// <remarks>If not assume EAPCe</remarks>
        private bool IsOwnedByNato()
        {
            return Caveat.IsNatoCommunity;
        }

        /// <summary>
        /// Gets the next available sequence number for the document type
        /// </summary>
        /// <returns></returns>
        public int GetNextSequenceNumber()
        {
            int sequenceNumber = 1;
            var highestAc322Document = GetHighestAc322Document();

            if (highestAc322Document != null)
            {
                sequenceNumber = highestAc322Document.Number + 1;
            }

            return sequenceNumber;
        }

        /// <summary>
        /// Gets the AC322 document with the highest document number
        /// </summary>
        /// <returns>AC322 number</returns>
        private Ac322Document GetHighestAc322Document()
        {
            var repository = m_unitOfWork.GetRepository<Ac322Document>();
            var highestAc322Document = repository.Get(
                document => document.Year == Year
                            && document.SubType == DocumentType
                            && document.Group.Id == TargetSubStructure.Id
                            && document.Owner.Id == Caveat.Id)
                            .OrderByDescending(document => document.Number)
                .FirstOrDefault();
            return highestAc322Document;
        }

        /// <summary>
        /// Determines the abbreviation to be used in the document number based on type of document
        /// </summary>
        /// <returns>Abbreviation</returns>
        private string GetDocumentTypeAbbreviation()
        {
            string abbreviation = string.Empty;

            switch (DocumentType)
            {
                case Ac322DocumentSubType.Agenda:
                    abbreviation = "A";
                    break;
                case Ac322DocumentSubType.Document:
                    abbreviation = "D";
                    break;
                case Ac322DocumentSubType.DecisionSheet:
                    abbreviation = "DS";
                    break;
                case Ac322DocumentSubType.Notice:
                    abbreviation = "N";
                    break;
                case Ac322DocumentSubType.Record:
                    abbreviation = "R";
                    break;
                case Ac322DocumentSubType.WorkingPaper:
                    abbreviation = "WP";
                    break;
                default:
                    throw new NotSupportedException("This AC322 document subtype is not supported.");
            }

            return abbreviation;
        }
    }
}
