using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;

namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// A number generator for an Ac322 Extension document
    /// </summary>
    public class Ac322ExtensionNumberGenerator : IDocumentNumberGenerator
    {
        /// <summary>
        /// The abbreviation of the document type
        /// </summary>
        private string _mAbbreviation;

        private int _mAbbreviationCount;

        /// <summary>
        /// The unit of work for processing the correct number
        /// </summary>
        private UnitOfWork _mUnitOfWork;

        /// <summary>
        /// Constructor for the number generator
        /// </summary>
        /// <param name="unitOfWork">Unit of Work for processing the correct number for the extension document</param>
        public Ac322ExtensionNumberGenerator(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException("unitOfWork", "unitOfWork cannot be null.");
            }

            _mUnitOfWork = unitOfWork;
        }

        /// <summary>
        /// The base document that the Extension document derives from
        /// </summary>
        public Ac322Document BaseDocument { get; set; }

        /// <summary>
        /// The type of document that the extension document is
        /// </summary>
        public Ac322DocumentSubType DocumentType { get; set; }

        /// <summary>
        /// Generates the number for a document.
        /// </summary>
        /// <returns>Generated number for the document.</returns>
        public string GetNumber()
        {
            var returnNumber = string.Empty;
            if (BaseDocument == null)
            {
                throw new NullReferenceException("BaseDocument cannot be null.");
            }

            _mAbbreviation = GetDocumentTypeAbbreviation();
            var isPublished = BaseDocument.GetPublishedRevisions().Any();
            if (isPublished)
            {
                var extensionDocumentsOfType = _mUnitOfWork.GetRepository<Ac322Document>()
                    .Get(m => m.RelatedDocument.Id == BaseDocument.Id && m.SubType == DocumentType);
                var containsUnpublishedDocuments = extensionDocumentsOfType.Any(m => !m.GetPublishedRevisions().Any());

                if (!extensionDocumentsOfType.Any() || !containsUnpublishedDocuments)
                {
                    _mAbbreviationCount = extensionDocumentsOfType.Count() + 1;
                    returnNumber = string.Format(
                        "{0}-{1}{2}",
                        BaseDocument.DocumentNumber,
                        _mAbbreviation,
                        _mAbbreviationCount);
                }
                else
                {
                    if (containsUnpublishedDocuments)
                    {
                        var unpublishedDocument =
                            extensionDocumentsOfType
                                .FirstOrDefault(m => m.GetUnpublishedRevision() != null);
                        throw new UnPublishedRevisionException(
                            string.Format(
                                "An extension document of type '{0}' is currently unpublished for the document '{1}'." +
                                " Please publish the document '{2}' to create another extension of this type. ",
                                DocumentType,
                                BaseDocument.DocumentNumber,
                                unpublishedDocument.DocumentNumber));
                    }
                }
            }

            return returnNumber;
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
        /// Determines the abbreviation to be used in the extension document number based on type of document
        /// </summary>
        /// <returns>Abbreviation to be used in extension document</returns>
        private string GetDocumentTypeAbbreviation()
        {
            string abbreviation = string.Empty;

            switch (DocumentType)
            {
                case Ac322DocumentSubType.Addendum:
                    abbreviation = "ADD";
                    break;
                case Ac322DocumentSubType.Modification:
                    abbreviation = "MOD";
                    break;
                case Ac322DocumentSubType.Corrigendum:
                    abbreviation = "COR";
                    break;
                case Ac322DocumentSubType.ActionSheet:
                    abbreviation = "AS";
                    break;
                case Ac322DocumentSubType.Revision:
                    abbreviation = "REV";
                    break;
                default:
                    throw new NotSupportedException("This AC322 Extended Document subtype is not supported.");
            }

            return abbreviation;
        }
    }
}
