namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Document types submitted at the document level
    /// </summary>
    public class CapabilityTeamDocumentType : DocumentType
    {
        /// <summary>
        /// EF constructor
        /// </summary>
        protected CapabilityTeamDocumentType()
            : base()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the document type</param>
        /// <param name="isDeprecated">Whether deprecated or not</param>
        public CapabilityTeamDocumentType(string name, bool isDeprecated)
            : base(name, isDeprecated)
        {
        }
    }
}
