using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// A number generator for an Ac322 Extension document
    /// </summary>
    public class Ac322ExtensionNumberGenerator
    {
        /// <summary>
        /// The base document that the Extension document derives from
        /// </summary>
        public Ac322Document BaseDocument { get; set; }

        /// <summary>
        /// The type of document that the extension document is
        /// </summary>
        public Ac322DocumentSubType DocumentType { get; set; }

        /// <summary>
        /// The abbreviation of the document type
        /// </summary>
        private string _mAbbreviation;

        /// <summary>
        /// The unit of work for processing the correct number
        /// </summary>
        private UnitOfWork _mUnitOfWork;

        private int _mAbbreviationCount;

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
        /// Gets document number
        /// </summary>
        /// <returns>Document number</returns>
        public string GetNumber()
        {
            var returnNumber = "";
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

                if (!extensionDocumentsOfType.Any())
                {
                     _mAbbreviationCount = extensionDocumentsOfType.Count() + 1;
                    returnNumber = string.Format("{0}-{1}{2}", BaseDocument.DocumentNumber, _mAbbreviation,
                        _mAbbreviationCount);
                }
                else
                {
                    if (!extensionDocumentsOfType.Any(m => m.GetPublishedRevisions().Any()))
                    {
                        //Not good.
                    }
                    else
                    {
                        _mAbbreviationCount = extensionDocumentsOfType.Count() + 1;
                        returnNumber = string.Format("{0}-{1}{2}", BaseDocument.DocumentNumber, _mAbbreviation,
                            _mAbbreviationCount);
                    }
                }

               
          
            }
            return returnNumber;
        }

        /// <summary>
        /// Determines the abbreviation to be used in the extension document number based on type of document
        /// </summary>
        /// <returns>Abbreviation to be used in extension document</returns>
        private string GetDocumentTypeAbbreviation()
        {
            string abbreviation = "";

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
                default:
                    throw new NotSupportedException("This AC322 Extended Document subtype is not supported.");

            }
            return abbreviation;
        }
    }
}
