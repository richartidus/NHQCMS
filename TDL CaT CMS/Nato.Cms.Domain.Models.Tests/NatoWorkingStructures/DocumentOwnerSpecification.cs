using System;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Contains the specification for document owner entity type used by the document owner entity test class base.
    /// </summary>
    /// <typeparam name="TDocumentOwner">Type of Document Owner that the specification represents.</typeparam>
    public class DocumentOwnerSpecification<TDocumentOwner>
        where TDocumentOwner : DocumentOwner
    {
        /// <summary>
        /// Gets or sets the valid abbreviations for the document owner
        /// </summary>
        public string[] ValidAbbreviationExamples { get; set; }

        /// <summary>
        /// Gets or sets the examples of invalid abbreviations for the document owner
        /// </summary>
        public string[] InvalidAbbreviationExamples { get; set; }

        /// <summary>
        /// Gets or sets a factory method that returns a newly constructed valid example of the participating entity
        /// </summary>
        public Func<TDocumentOwner> ExampleFactoryMethod { get; set; }

        /// <summary>
        /// Gets or sets a list of valid names
        /// </summary>
        public string[] ValidNameExamples { get; set; }

        /// <summary>
        /// Gets or sets the examples of invalid names
        /// </summary>
        public string[] InvalidNameExamples { get; set; }
    }
}
