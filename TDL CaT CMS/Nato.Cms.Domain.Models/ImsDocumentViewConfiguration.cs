using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Entity for storing <see cref="ImsDocument"/> view configurations.
    /// </summary>
    public class ImsDocumentViewConfiguration : DataStoreEntityBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentViewConfiguration"/> class.
        /// </summary>
        /// <param name="id">The Id to set on the entity..</param>
        public ImsDocumentViewConfiguration(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentViewConfiguration"/> class.
        /// </summary>
        /// <param name="document">The document to flag as archived.</param>
        public ImsDocumentViewConfiguration(ImsDocument document)
        {
            Document = document;
            ShowInList = true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentViewConfiguration"/> class.
        /// </summary>
        /// <remarks>
        /// Required for EF model binding.
        /// </remarks>
        protected ImsDocumentViewConfiguration()
        {
        }

        /// <summary>
        /// Gets or sets the document that is flagged as archived.
        /// </summary>
        public virtual ImsDocument Document { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="ImsDocument"/> that is flagged as archived.
        /// </summary>
        public int ImsDocumentId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="ImsDocument"/> should be shown in the list.
        /// </summary>
        public bool ShowInList { get; set; }
    }
}
