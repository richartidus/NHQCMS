using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    public class ImstamDocumentNumberGenerator : IDocumentNumberGenerator
    {
        /// <summary>
        /// Unit of work this class will use to retrieve data
        /// </summary>
        private UnitOfWork m_unitOfWork;

        /// <summary>
        /// Generates AC322 document numbers
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use in retrieving data</param>
        public ImstamDocumentNumberGenerator(UnitOfWork unitOfWork)
        {
            m_unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Year document was generated
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// Gets document number
        /// </summary>
        /// <returns>Document number</returns>
        public string GetNumber()
        {
            const string numberFormat = "IMSTAM(NHQC3S){0:D4}-{1}";

            return string.Format(numberFormat, GetNextSequenceNumber(), Year);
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

            var documentWithHigestSequenceNumber = GetImstamDocumentWithHighestSequenceNumber();

            if (documentWithHigestSequenceNumber != null)
            {
                nextSequenceNumber = documentWithHigestSequenceNumber.Number + 1;
            }

            return nextSequenceNumber;
        }

        /// <summary>
        /// Retrieves the document with the highest sequence number for the select year
        /// </summary>
        /// <returns>Retrieved document</returns>
        private ImstamDocument GetImstamDocumentWithHighestSequenceNumber()
        {
            var repository = m_unitOfWork.GetRepository<ImstamDocument>();

            var higestDocument = repository.Get(document => document.Year == Year)
                .OrderByDescending(document => document.Number)
                .FirstOrDefault();

            return higestDocument;
        }
    }
}
