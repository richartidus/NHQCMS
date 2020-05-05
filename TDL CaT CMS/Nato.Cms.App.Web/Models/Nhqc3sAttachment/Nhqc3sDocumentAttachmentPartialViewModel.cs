using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;

namespace Nato.Cms.App.Web.Models.Nhqc3s
{
    /// <summary>
    /// View model for the partial to manage <see cref="Nhqc3sDocumentAttachment"/>s within an
    /// <see cref="Nhqc3sDocument"/>.
    /// </summary>
    public class Nhqc3sDocumentAttachmentPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocumentAttachmentPartialViewModel"/> class.
        /// </summary>
        /// <param name="nhqc3sDocument">
        /// The <see cref="Nhqc3sDocument"/> that the <see cref="Nhqc3sDocumentAttachment"/>s belong to.
        /// </param>
        /// <param name="attachmentProperty">
        /// Expression to the list of <see cref="Nhqc3sDocumentAttachment"/>s being represented.
        /// </param>
        /// <param name="canEditMetadata">Whether the metadata can be edited.</param>
        public Nhqc3sDocumentAttachmentPartialViewModel(
            Nhqc3sDocument nhqc3sDocument,
            Expression<Func<Nhqc3sDocument, IEnumerable<Nhqc3sDocumentAttachment>>> attachmentProperty,
            bool canEditMetadata)
        {
            if (nhqc3sDocument == null)
            {
                throw new ArgumentNullException(nameof(nhqc3sDocument));
            }

            if (attachmentProperty == null)
            {
                throw new ArgumentNullException(nameof(attachmentProperty));
            }

            Nhqc3sDocumentId = nhqc3sDocument.Id;
            CanEditMetadata = canEditMetadata;

            var documentAttachments = attachmentProperty.Compile().Invoke(nhqc3sDocument);
            Attachments = documentAttachments
                .Select(documentAttachment => new Nhqc3sDocumentAttachmentPartialItemViewModel(documentAttachment))
                .OrderBy(documentAttachment => documentAttachment.Position);
        }

        /// <summary>
        /// Gets the database ID of the <see cref="Nhqc3sDocument"/>.
        /// </summary>
        public int Nhqc3sDocumentId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="Nhqc3sDocumentAttachment"/> that belong
        /// to the <see cref="Nhqc3sDocument"/>.
        /// </summary>
        public IEnumerable<Nhqc3sDocumentAttachmentPartialItemViewModel> Attachments { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the metadata can be edited.
        /// </summary>
        public bool CanEditMetadata { get; }
    }
}