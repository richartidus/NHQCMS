using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References.Record.CommentModal
{
    /// <summary>
    /// View model for commenting on a <see cref="RecordReference"/>.
    /// </summary>
    public class CommentRecordReferenceViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommentRecordReferenceViewModel"/> class.
        /// </summary>
        /// <param name="referenceToComment"><see cref="RecordReference"/> to comment on.</param>
        public CommentRecordReferenceViewModel(RecordReference referenceToComment)
        {
            if (referenceToComment == null)
            {
                throw new ArgumentNullException(nameof(referenceToComment));
            }

            Id = referenceToComment.Id;
            DocumentNumberForRevision = referenceToComment.Revision.DocumentNumberForRevision;
            Comments = referenceToComment.Comments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentRecordReferenceViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public CommentRecordReferenceViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="RecordReference"/> being commented on.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the description of the <see cref="RecordReference"/> being commented on.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumberForRevision { get; private set; }

        /// <summary>
        /// Gets or sets the comments for the <see cref="RecordReference"/> being commented on.
        /// </summary>
        public string Comments { get; set; }
    }
}