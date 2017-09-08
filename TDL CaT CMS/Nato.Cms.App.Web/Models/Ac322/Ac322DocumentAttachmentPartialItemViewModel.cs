using System;
using System.ComponentModel;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.App.Web.Models.Ac322
{
    /// <summary>
    /// View model for an individual <see cref="Ac322DocumentAttachment"/> within a panel partial.
    /// </summary>
    public class Ac322DocumentAttachmentPartialItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentAttachmentPartialItemViewModel"/> class.
        /// </summary>
        /// <param name="attachment">Attachment the view model will represent.</param>
        public Ac322DocumentAttachmentPartialItemViewModel(Ac322DocumentAttachment attachment)
        {
            if (attachment == null)
            {
                throw new ArgumentNullException(nameof(attachment));
            }

            Id = attachment.Id;
            Position = attachment.Position;
            Group = attachment.AttachedRevision.Document.Group.Name;
            Type = attachment.AttachedRevision.Document.Type.Name;
            RevisionId = attachment.AttachedRevision.Id;
            DocumentNumber = attachment.AttachedRevision.DocumentNumberForRevision;
        }

        /// <summary>
        /// Gets the database ID of the attachment.
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Gets the position for the attachment within the <see cref="Ac322Document"/>.
        /// </summary>
        public int Position { get; private set; }

        /// <summary>
        /// Gets the group the attachments <see cref="Revision"/> belongs to.
        /// </summary>
        public string Group { get; private set; }

        /// <summary>
        /// Gets the type of document the attachments <see cref="Revision"/> is.
        /// </summary>
        public string Type { get; private set; }

        /// <summary>
        /// Gets the identifier of the attachments <see cref="Revision"/>.
        /// </summary>
        public int RevisionId { get; private set; }

        /// <summary>
        /// Gets the document number of the attachments <see cref="Revision"/>.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumber { get; private set; }
    }
}
