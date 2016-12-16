using System.Web;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Models;

namespace Nato.Cms.Domain.Services.DocumentService.MeetingDocumentAssociation.Models
{
    /// <summary>
    /// Base builder for constructing a <see cref="DocumentModel"/>.
    /// </summary>
    /// <typeparam name="TBuilder">The type of builder that is to be returned.</typeparam>
    public abstract class BaseDocumentAssociationModelBuilder<TBuilder>
        where TBuilder : BaseDocumentAssociationModelBuilder<TBuilder>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDocumentAssociationModelBuilder{TBuilder}"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for interaction with the database.</param>
        public BaseDocumentAssociationModelBuilder(UnitOfWork unitOfWork)
        {
            unitOfWork.EnsureNotNull(nameof(unitOfWork));

            UnitOfWork = unitOfWork;
        }

        /// <summary>
        /// Gets or sets the unit of work for interaction with the database.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Domain.Models.Group"/> for the document.
        /// </summary>
        protected Group Group { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Domain.Models.Meeting"/> for the document.
        /// </summary>
        protected Meeting Meeting { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Domain.Models.Classification"/> for the document.
        /// </summary>
        protected Classification Classification { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Domain.Models.Releasability"/> for the document.
        /// </summary>
        protected Releasability Releasability { get; set; }

        /// <summary>
        /// Gets or sets the title of the document.
        /// </summary>
        protected string Title { get; set; }

        /// <summary>
        /// Gets or sets the author of the document.
        /// </summary>
        protected User Author { get; set; }

        /// <summary>
        /// Gets or sets the uploaded file.
        /// </summary>
        protected HttpPostedFileBase File { get; set; }

        /// <summary>
        /// Gets or sets the sequence number.
        /// </summary>
        protected int? SequenceNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the sequence number should be automatically generated.
        /// </summary>
        protected bool AutoGenerateNumber { get; set; }

        /// <summary>
        /// Associates the sequence number.
        /// </summary>
        /// <param name="sequenceNumber">The sequence number that is being associated.</param>
        /// <returns>Builder with the sequence number set.</returns>
        public TBuilder WithSequenceNumber(int? sequenceNumber)
        {
            SequenceNumber = sequenceNumber;
            return this as TBuilder;
        }

        /// <summary>
        /// Associates whether to automatically generate the sequence number.
        /// </summary>
        /// <param name="autoGenerateNumber">The sequence number that is being associated.</param>
        /// <returns>Builder with the sequence number set.</returns>
        public TBuilder WithAutoGenerateNumber(bool autoGenerateNumber)
        {
            AutoGenerateNumber = autoGenerateNumber;
            return this as TBuilder;
        }

        /// <summary>
        /// Associates the Id of the <see cref="Domain.Models.Group"/>.
        /// </summary>
        /// <param name="groupId">Id of the <see cref="Domain.Models.Group"/>.</param>
        /// <returns>Builder with the <see cref="Domain.Models.Group"/> set.</returns>
        public TBuilder WithGroupId(int groupId)
        {
            Group = UnitOfWork.GetRepository<Group>().Get(groupId);
            return this as TBuilder;
        }

        /// <summary>
        /// Associates the Id of the <see cref="Domain.Models.Meeting"/>.
        /// </summary>
        /// <param name="meetingId">Id of the <see cref="Domain.Models.Meeting"/>.</param>
        /// <returns>Builder with the <see cref="Domain.Models.Meeting"/> set.</returns>
        public TBuilder WithMeetingId(int meetingId)
        {
            Meeting = UnitOfWork.GetRepository<Meeting>().Get(meetingId);
            return this as TBuilder;
        }

        /// <summary>
        /// Associates the <see cref="Domain.Models.Classification"/>.
        /// </summary>
        /// <param name="classificationId">The Id of the <see cref="Domain.Models.Classification"/>.</param>
        /// <returns>Builder with the <see cref="Domain.Models.Classification"/>.</returns>
        public TBuilder WithClassificationId(int classificationId)
        {
            Classification = UnitOfWork.GetRepository<Classification>().Get(classificationId);
            return this as TBuilder;
        }

        /// <summary>
        /// Associates the <see cref="Domain.Models.Releasability"/>.
        /// </summary>
        /// <param name="releasability">The releasability to associate.</param>
        /// <returns>Builder with the <see cref="Domain.Models.Releasability"/>.</returns>
        public TBuilder WithReleasability(Releasability releasability)
        {
            Releasability = releasability;
            return this as TBuilder;
        }

        /// <summary>
        /// Associates the Author.
        /// </summary>
        /// <param name="user">The Author to associate.</param>
        /// <returns>Builder with the Author set.</returns>
        public TBuilder WithAuthor(User user)
        {
            Author = user;
            return this as TBuilder;
        }

        /// <summary>
        /// Associates the Title of the document.
        /// </summary>
        /// <param name="title">Title to associate.</param>
        /// <returns>Builder with the Title of the document set.</returns>
        public TBuilder WithTitle(string title)
        {
            Title = title;
            return this as TBuilder;
        }

        /// <summary>
        /// Associates the File.
        /// </summary>
        /// <param name="file">File to associate.</param>
        /// <returns>Builder with the <see cref="HttpPostedFileBase"/> set.</returns>
        public TBuilder WithFile(HttpPostedFileBase file)
        {
            File = file;
            return this as TBuilder;
        }
    }
}
