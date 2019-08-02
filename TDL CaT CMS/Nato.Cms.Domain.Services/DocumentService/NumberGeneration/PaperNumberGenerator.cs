using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Generator of document numbers for Capability Team papers
    /// </summary>
    public class PaperNumberGenerator : CapabilityTeamDocumentNumberGenerator
    {
        /// <summary>
        /// Paper type being generated.
        /// </summary>
        private PaperDocumentType _paperType;

        /// <summary>
        /// The sequence number, to be used if a value is assigned.
        /// </summary>
        private int? _sequenceNumber;

        /// <summary>
        /// The title of the document.
        /// </summary>
        private string _title;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaperNumberGenerator"/> class.
        /// </summary>
        /// <param name="unitOfWork">Data store to use for queries</param>
        public PaperNumberGenerator(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Sets the paper type to generate number for.
        /// </summary>
        /// <param name="paperType">Paper type.</param>
        /// <returns>This number generator.</returns>
        public PaperNumberGenerator SetPaperType(PaperDocumentType paperType)
        {
            _paperType = paperType;

            return this;
        }

        /// <summary>
        /// Sets the sequence number to generate the number for.
        /// </summary>
        /// <param name="sequenceNumber">Sequence number to generate.</param>
        /// <returns>The number generator.</returns>
        public PaperNumberGenerator SetSequenceNumber(int? sequenceNumber)
        {
            _sequenceNumber = sequenceNumber;

            return this;
        }

        /// <summary>
        /// Sets the title of the paper to generate the number for.
        /// </summary>
        /// <param name="title">Title of the paper.</param>
        /// <returns>Update number generator.</returns>
        public PaperNumberGenerator SetTitle(string title)
        {
            _title = title;

            return this;
        }

        /// <summary>
        /// Returns the next available document number.
        /// </summary>
        /// <returns>The number generator.</returns>
        public override string GetNumber()
        {
            var documentNumberPrefix = string.Format(
                "{0}-{1}-M{2:00}-{3}{4:00}",
                Meeting.Group.DocumentPrefix,
                Originator.Abbreviation,
                Meeting.Number,
                _paperType.PaperTypeAbbreviaton,
                GetSequenceNumber());

            return documentNumberPrefix;
        }

        /// <summary>
        /// Gets the sequence number component of the document number.
        /// </summary>
        /// <returns>Generated sequence number.</returns>
        public int GetSequenceNumber()
        {
            return _sequenceNumber ?? GetNextPaperSequenceNumber();
        }

        /// <summary>
        /// Gets the document number for the specific revision the number is being generated for.
        /// </summary>
        /// <returns>Document number for the revision.</returns>
        public override string GetDocumentNumberForRevision()
        {
            string documentNumber;

            if (_revisionNumber.HasValue && _revisionNumber > 0)
            {
                documentNumber = $"{GetNumber()}-R{_revisionNumber}";
            }
            else
            {
                documentNumber = $"{GetNumber()}";
            }

            return documentNumber;
        }

        /// <summary>
        /// Return the base number from the provided properties.
        /// </summary>
        /// <returns>The number generator.</returns>
        public string GetBaseNumber()
        {
            var documentNumberPrefix = string.Format(
                "{0}-{1}-M{2:00}",
                Meeting.Group.DocumentPrefix,
                Originator.Abbreviation,
                Meeting.Number);

            return documentNumberPrefix;
        }

        /// <summary>
        /// Gets the next sequence number for the specified paper type
        /// </summary>
        /// <returns>Next paper sequence</returns>
        private int GetNextPaperSequenceNumber()
        {
            var nextPaperSequenceNumber = 1;
            var documents = GetRepository<Document>().Get(
                document =>
                    document.Type.Id == _paperType.Id &&
                    document.Originator.Id == Originator.Id &&
                    document.Revisions
                        .Any(revision => revision.Meeting.Id == Meeting.Id));

            var currentDraftPapers = documents
                    .SelectMany(document => document.Revisions
                        .Where(revision => revision.Status == RevisionStatus.Draft));

            var currentPublishedPapers = documents
                    .SelectMany(document => document.Revisions
                        .Where(revision => revision.Status == RevisionStatus.Approved));

            var currentDraftPaperNumber = 0;
            if (currentDraftPapers.Any())
            {
                currentDraftPaperNumber = (int)currentDraftPapers.Max(paper => paper.Document.SequenceNumber);
            }

            var currentPublishedPaperNumber = 0;
            if (currentPublishedPapers.Any())
            {
                currentPublishedPaperNumber = (int)currentPublishedPapers.Max(paper => paper.Document.SequenceNumber);
            }

            if (currentPublishedPaperNumber > currentDraftPaperNumber)
            {
                nextPaperSequenceNumber = currentPublishedPaperNumber + 1;
            }
            else
            {
                nextPaperSequenceNumber = currentDraftPaperNumber + 1;
            }

            return nextPaperSequenceNumber;
        }
    }
}
