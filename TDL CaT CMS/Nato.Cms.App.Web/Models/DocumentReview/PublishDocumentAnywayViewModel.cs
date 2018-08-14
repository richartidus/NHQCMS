namespace Nato.Cms.App.Web.Models.DocumentReview
{
    /// <summary>
    /// View model for the confirmation modal to publish a document anyway.
    /// </summary>
    public class PublishDocumentAnywayViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="PublishDocumentAnywayViewModel"/> class.
        /// </summary>
        /// <param name="id">The Id of the document to publish.</param>
        public PublishDocumentAnywayViewModel(int id)
        {
            Id = id;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PublishDocumentAnywayViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for MVC model binding.
        /// </remarks>
        public PublishDocumentAnywayViewModel()
        {
        }

        /// <summary>
        /// Gets the Id of the document to publish.
        /// </summary>
        public int Id { get; set; }
    }
}