using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.CommentModal
{
    /// <summary>
    /// View model for commenting on a <see cref="RecordAction"/>.
    /// </summary>
    public class CommentRecordActionViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommentRecordActionViewModel"/> class.
        /// </summary>
        /// <param name="actionToComment"><see cref="RecordAction"/> to comment on.</param>
        public CommentRecordActionViewModel(RecordAction actionToComment)
        {
            if (actionToComment == null)
            {
                throw new ArgumentNullException(nameof(actionToComment));
            }

            RecordActionId = actionToComment.Id;
            Description = actionToComment.Description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentRecordActionViewModel"/> class.
        /// </summary>
        /// <param name="commentToUpdate"><see cref="RecordActionComment"/> to update.</param>
        public CommentRecordActionViewModel(RecordActionComment commentToUpdate)
        {
            if (commentToUpdate == null)
            {
                throw new ArgumentNullException(nameof(commentToUpdate));
            }

            Id = commentToUpdate.Id;
            RecordActionId = commentToUpdate.RecordAction.Id;
            Description = commentToUpdate.RecordAction.Description;
            Comment = commentToUpdate.Comment;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentRecordActionViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public CommentRecordActionViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the comment (when being updated).
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the ID of the <see cref="RecordAction"/> being commented on.
        /// </summary>
        [Required]
        public int RecordActionId { get; set; }

        /// <summary>
        /// Gets the description of the <see cref="RecordAction"/> being commented on.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets or sets the comment for the <see cref="RecordAction"/> being commented on.
        /// </summary>
        [Required]
        public string Comment { get; set; }
    }
}
