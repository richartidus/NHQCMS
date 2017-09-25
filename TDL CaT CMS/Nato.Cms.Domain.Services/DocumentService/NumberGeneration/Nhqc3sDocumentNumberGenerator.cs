using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Number generator for NHQC3S documents
    /// </summary>
    public class Nhqc3sDocumentNumberGenerator : IDocumentNumberGenerator
    {
        /// <summary>
        /// Unit of work this class will use to retrieve data
        /// </summary>
        private UnitOfWork m_unitOfWork;

        /// <summary>
        /// Number generator for NHQC3S documents
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use in retrieving data</param>
        public Nhqc3sDocumentNumberGenerator(UnitOfWork unitOfWork)
        {
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Year document was generated
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Branch the document will be from
        /// </summary>
        public Branch Branch { get; set; }

        /// <summary>
        /// Gets document number
        /// </summary>
        /// <returns>Document number</returns>
        public string GetNumber()
        {
            const string numberFormat = "NHQC3S({0}){1:D4}-{2}";

            return string.Format(numberFormat, Branch.Name, GetNextSequenceNumber(), Year);
        }

        /// <summary>
        /// Gets the document number for the specific revision the number is being generated for.
        /// </summary>
        /// <returns>Document number for the revision.</returns>
        public string GetDocumentNumberForRevision()
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Returns the next available sequence number for the IMSTAM document
        /// </summary>
        /// <returns>Next sequence number</returns>
        public int GetNextSequenceNumber()
        {
            var nextSequenceNumber = 1;

            var documentWithHigestSequenceNumber = GetNhqc3sDocumentWithHighestSequenceNumber();

            if (documentWithHigestSequenceNumber != null)
            {
                nextSequenceNumber = documentWithHigestSequenceNumber.Number + 1;
            }

            return nextSequenceNumber;
        }

        /// <summary>
        /// Retrieves the document with the highest sequence number for the selected year and branch
        /// </summary>
        /// <returns>Retrieved document</returns>
        private Nhqc3sDocument GetNhqc3sDocumentWithHighestSequenceNumber()
        {
            var repository = m_unitOfWork.GetRepository<Nhqc3sDocument>();

            var higestDocument = repository.Get(
                document => document.Year == Year
                            && document.Branch.Id == Branch.Id)
                .OrderByDescending(document => document.Number)
                .FirstOrDefault();

            return higestDocument;
        }
    }
}
