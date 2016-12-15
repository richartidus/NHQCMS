using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.App.Web.Models.Ac322
{
    /// <summary>
    /// View model for the partial to manage <see cref="Ac322DocumentAttachment"/>s within an
    /// <see cref="Ac322Document"/>.
    /// </summary>
    public class Ac322DocumentAttachmentPartialViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentAttachmentPartialViewModel"/> class.
        /// </summary>
        /// <param name="ac322Document">
        /// The <see cref="Ac322Document"/> that the <see cref="Ac322DocumentAttachment"/>s belong to.
        /// </param>
        /// <param name="attachmentProperty">
        /// Expression to the list of <see cref="Ac322DocumentAttachment"/>s being represented.
        /// </param>
        /// <param name="canEditMetadata">Whether the metadata can be edited.</param>
        public Ac322DocumentAttachmentPartialViewModel(
            Ac322Document ac322Document,
            Expression<Func<Ac322Document, IEnumerable<Ac322DocumentAttachment>>> attachmentProperty,
            bool canEditMetadata)
        {
            if (ac322Document == null)
            {
                throw new ArgumentNullException(nameof(ac322Document));
            }

            if (attachmentProperty == null)
            {
                throw new ArgumentNullException(nameof(attachmentProperty));
            }

            Ac322DocumentId = ac322Document.Id;
            CanEditMetadata = canEditMetadata;

            var documentAttachments = attachmentProperty.Compile().Invoke(ac322Document);
            Attachments = documentAttachments
                .Select(documentAttachment => new Ac322DocumentAttachmentPartialItemViewModel(documentAttachment))
                .OrderBy(documentAttachment => documentAttachment.Position);
        }

        /// <summary>
        /// Gets the database ID of the <see cref="Ac322Document"/>.
        /// </summary>
        public int Ac322DocumentId { get; private set; }

        /// <summary>
        /// Gets the list of view models that represent the list of <see cref="Ac322DocumentAttachment"/> that belong
        /// to the <see cref="Ac322Document"/>.
        /// </summary>
        public IEnumerable<Ac322DocumentAttachmentPartialItemViewModel> Attachments { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the metadata can be edited.
        /// </summary>
        public bool CanEditMetadata { get; }
    }
}