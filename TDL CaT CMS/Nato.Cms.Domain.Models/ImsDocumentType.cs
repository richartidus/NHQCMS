namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Contains document type information on IMS document types
    /// </summary>
    public class ImsDocumentType : DocumentType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentType"/> class.
        /// </summary>
        /// <remarks>Entity Framework constructor.</remarks>
        protected ImsDocumentType()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentType"/> class.
        /// </summary>
        /// <param name="name">Name of the document type</param>
        public ImsDocumentType(string name)
            : base(name, false)
        {
        }
    }
}
