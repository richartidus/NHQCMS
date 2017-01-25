using System;
using System.Runtime.Serialization;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.RecordActionComments
{
    /// <summary>
    /// Exception thrown when an edit operation is performed on a non-editable <see cref="RecordActionComment"/>.
    /// </summary>
    [Serializable]
    public class NonEditableCommentException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NonEditableCommentException"/> class.
        /// </summary>
        /// <param name="nonEditableComment">Non-editable comment that caused the exception.</param>
        public NonEditableCommentException(RecordActionComment nonEditableComment)
        {
            NonEditableComment = nonEditableComment;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NonEditableCommentException"/> class.
        /// </summary>
        /// <param name="info">Info of the serialization.</param>
        /// <param name="context">Context of the serialization.</param>
        protected NonEditableCommentException(
            SerializationInfo info,
            StreamingContext context)
            : base(info, context)
        {
        }

        /// <summary>
        /// Gets the non-editable comment that caused the exception.
        /// </summary>
        public RecordActionComment NonEditableComment { get; }
    }
}
