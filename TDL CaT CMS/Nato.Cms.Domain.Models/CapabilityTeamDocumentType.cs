namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Document types submitted at the document level
    /// </summary>
    public class CapabilityTeamDocumentType : DocumentType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityTeamDocumentType"/> class.
        /// </summary>
        /// <remarks>Entity Framework constructor.</remarks>
        /// <param name="name">Name of the document type</param>
        /// <param name="isDeprecated">Whether deprecated or not</param>
        public CapabilityTeamDocumentType(string name, bool isDeprecated)
            : base(name, isDeprecated)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityTeamDocumentType"/> class.
        /// </summary>
        /// <remarks>Entity Framework constructor.</remarks>
        protected CapabilityTeamDocumentType()
            : base()
        {
        }
    }
}
