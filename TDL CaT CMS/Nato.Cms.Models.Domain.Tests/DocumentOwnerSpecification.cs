using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Contains the specification for document owner entity type used by the document owner entity test class base.
    /// </summary>
    public class DocumentOwnerSpecification<TDocumentOwner> : NatoWorkingStructureSpecification<TDocumentOwner> where TDocumentOwner:DocumentOwner
    {
        /// <summary>
        /// Valid abbreviations for the document owner
        /// </summary>
        public string[] ValidAbbreviationExamples { get; set; }

        /// <summary>
        /// Examples of invalid abbreviations for the document owner
        /// </summary>
        public string[] InvalidAbbreviationExamples { get; set; }
    }
    
}
