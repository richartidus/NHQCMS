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

            Id = actionToComment.Id;
            Description = actionToComment.Description;
            Comments = actionToComment.Comments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CommentRecordActionViewModel"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for MVC model binding.</remarks>
        public CommentRecordActionViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the ID of the <see cref="RecordAction"/> being commented on.
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Gets the description of the <see cref="RecordAction"/> being commented on.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// Gets or sets the comments for the <see cref="RecordAction"/> being commented on.
        /// </summary>
        public string Comments { get; set; }
    }
}